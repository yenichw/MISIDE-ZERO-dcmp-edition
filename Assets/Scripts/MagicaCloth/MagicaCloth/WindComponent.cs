using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public abstract class WindComponent : BaseComponent
	{
		[SerializeField]
		[Range(0f, 100f)]
		protected float main = 5f;

		[SerializeField]
		[Range(0f, 1f)]
		protected float turbulence = 1f;

		[SerializeField]
		[Range(0f, 1f)]
		protected float frequency = 1f;

		[SerializeField]
		protected Vector3 areaSize = new Vector3(5f, 5f, 5f);

		[SerializeField]
		protected float areaRadius = 5f;

		[SerializeField]
		[Range(-180f, 180f)]
		protected float directionAngleX;

		[SerializeField]
		[Range(-180f, 180f)]
		protected float directionAngleY;

		[SerializeField]
		protected PhysicsManagerWindData.DirectionType directionType;

		[SerializeField]
		protected BezierParam attenuation = new BezierParam(1f, 1f, useEval: false, 0f, useCval: false);

		protected int windId = -1;

		protected RuntimeStatus status = new RuntimeStatus();

		public float Main
		{
			get
			{
				return main;
			}
			set
			{
				main = Mathf.Clamp(value, 0f, 100f);
				status.SetDirty();
			}
		}

		public float Turbulence
		{
			get
			{
				return turbulence;
			}
			set
			{
				turbulence = Mathf.Clamp01(value);
				status.SetDirty();
			}
		}

		public float Frequency
		{
			get
			{
				return frequency;
			}
			set
			{
				frequency = Mathf.Clamp01(value);
				status.SetDirty();
			}
		}

		public Vector3 MainDirection
		{
			get
			{
				return base.transform.TransformDirection(GetLocalDirection());
			}
			set
			{
				Vector3 vector = base.transform.InverseTransformDirection(value);
				directionAngleX = Mathf.Atan2(vector.z, vector.x) * 57.29578f;
				directionAngleY = Mathf.Atan2(vector.z, vector.y) * 57.29578f;
				status.SetDirty();
			}
		}

		public float DirectionAngleX
		{
			get
			{
				return directionAngleX;
			}
			set
			{
				directionAngleX = value;
				status.SetDirty();
			}
		}

		public float DirectionAngleY
		{
			get
			{
				return directionAngleY;
			}
			set
			{
				directionAngleY = value;
				status.SetDirty();
			}
		}

		public Vector3 AreaSize
		{
			get
			{
				return areaSize;
			}
			set
			{
				areaSize = math.max(value, 0.1f);
				status.SetDirty();
			}
		}

		public float AreaRadius
		{
			get
			{
				return areaRadius;
			}
			set
			{
				areaRadius = math.max(value, 0.1f);
				status.SetDirty();
			}
		}

		public PhysicsManagerWindData.DirectionType DirectionType
		{
			get
			{
				return directionType;
			}
			set
			{
				directionType = value;
				status.SetDirty();
			}
		}

		internal RuntimeStatus Status => status;

		public void SetAttenuation(float sval, float eval, bool useEval = true, float cval = 0f, bool useCval = false)
		{
			attenuation.SetParam(sval, eval, useEval, cval, useCval);
			status.SetDirty();
		}

		protected virtual void Reset()
		{
			ResetParams();
		}

		protected virtual void OnValidate()
		{
			areaSize = math.max(areaSize, 0.1f);
			areaRadius = math.max(areaRadius, 0.1f);
			if (Application.isPlaying)
			{
				status.SetDirty();
			}
		}

		private void OnDidApplyAnimationProperties()
		{
			if (Application.isPlaying)
			{
				status.SetDirty();
			}
		}

		protected virtual void Start()
		{
			Init();
		}

		internal virtual void OnEnable()
		{
			status.SetEnable(sw: true);
			status.UpdateStatus();
		}

		internal virtual void OnDisable()
		{
			status.SetEnable(sw: false);
			status.UpdateStatus();
		}

		protected virtual void OnDestroy()
		{
			OnDispose();
			status.SetDispose();
		}

		protected virtual void Update()
		{
			if (status.IsInitSuccess)
			{
				bool runtimeError = !VerifyData();
				status.SetRuntimeError(runtimeError);
				status.UpdateStatus();
				if (status.IsActive)
				{
					OnUpdate();
				}
			}
		}

		private void Init()
		{
			status.UpdateStatusAction = OnUpdateStatus;
			status.OwnerFunc = () => this;
			if (status.IsInitComplete || status.IsInitStart)
			{
				return;
			}
			status.SetInitStart();
			if (!VerifyData())
			{
				status.SetInitError();
				return;
			}
			OnInit();
			if (!status.IsInitError)
			{
				status.SetInitComplete();
				status.UpdateStatus();
			}
		}

		protected void OnUpdateStatus()
		{
			if (status.IsActive)
			{
				OnActive();
			}
			else
			{
				OnInactive();
			}
		}

		internal virtual bool VerifyData()
		{
			return true;
		}

		protected virtual void OnInit()
		{
			CreateWind();
			if (Status.IsActive)
			{
				EnableWind();
			}
		}

		protected virtual void OnDispose()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				RemoveWind();
			}
		}

		protected virtual void OnUpdate()
		{
			if (status.IsDirty)
			{
				status.ClearDirty();
				ChangeParameter();
			}
		}

		protected virtual void OnActive()
		{
			EnableWind();
		}

		protected virtual void OnInactive()
		{
			DisableWind();
		}

		protected void EnableWind()
		{
			if (windId >= 0)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Wind.SetEnable(windId, sw: true, base.transform);
			}
		}

		protected void DisableWind()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance() && windId >= 0)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Wind.SetEnable(windId, sw: false, base.transform);
			}
		}

		private void RemoveWind()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance() && windId >= 0)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Wind.RemoveWind(windId);
			}
			windId = -1;
		}

		private void CreateWind()
		{
			windId = CreateSingleton<MagicaPhysicsManager>.Instance.Wind.CreateWind(GetWindType(), GetShapeType(), GetAreaSize(), IsAddition(), main, turbulence, frequency, GetLocalDirection(), GetDirectionType(), GetAreaVolume(), GetAreaLength(), attenuation);
			status.ClearDirty();
		}

		internal Vector3 GetLocalDirection()
		{
			return Quaternion.Euler(directionAngleX, directionAngleY, 0f) * Vector3.forward;
		}

		private void ChangeParameter()
		{
			if (windId >= 0)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Wind.SetParameter(windId, GetAreaSize(), IsAddition(), main, turbulence, frequency, GetLocalDirection(), GetAreaVolume(), GetAreaLength(), attenuation);
			}
		}

		public abstract PhysicsManagerWindData.WindType GetWindType();

		public abstract PhysicsManagerWindData.ShapeType GetShapeType();

		public abstract PhysicsManagerWindData.DirectionType GetDirectionType();

		public abstract bool IsAddition();

		public abstract Vector3 GetAreaSize();

		public abstract float GetAreaVolume();

		public abstract float GetAreaLength();

		protected abstract void ResetParams();
	}
}
