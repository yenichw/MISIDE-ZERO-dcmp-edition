using System;
using Unity.Jobs.LowLevel.Unsafe;
using UnityEngine;

namespace MagicaCloth
{
	[Serializable]
	public class UpdateTimeManager
	{
		public enum UpdateCount
		{
			_60 = 60,
			_90_Default = 90,
			_120 = 120,
			_150 = 150,
			_180 = 180
		}

		public enum UpdateMode
		{
			UnscaledTime = 0,
			OncePerFrame = 1,
			DelayUnscaledTime = 10
		}

		public enum UpdateLocation
		{
			AfterLateUpdate = 0,
			BeforeLateUpdate = 1
		}

		[SerializeField]
		private UpdateCount updatePerSeccond = UpdateCount._90_Default;

		[SerializeField]
		private UpdateMode updateMode;

		[SerializeField]
		private UpdateLocation updateLocation;

		private float timeScale = 1f;

		[SerializeField]
		[Range(0f, 1f)]
		private float futurePredictionRate = 1f;

		[SerializeField]
		private bool updateBoneScale;

		private int fixedUpdateCount;

		public int FixedUpdateCount => fixedUpdateCount;

		public int UpdatePerSecond => (int)updatePerSeccond;

		public float UpdateIntervalTime => 1f / (float)UpdatePerSecond;

		public float UpdatePower => 90f / (float)UpdatePerSecond;

		public float TimeScale
		{
			get
			{
				return timeScale;
			}
			set
			{
				timeScale = Mathf.Clamp01(value);
			}
		}

		public float DeltaTime => Time.deltaTime;

		public float PhysicsDeltaTime => Time.fixedDeltaTime * (float)fixedUpdateCount;

		public float AverageDeltaTime => Time.smoothDeltaTime;

		public bool IsUnscaledUpdate
		{
			get
			{
				if (updateMode != UpdateMode.UnscaledTime)
				{
					return updateMode == UpdateMode.DelayUnscaledTime;
				}
				return true;
			}
		}

		public bool IsDelay => updateMode == UpdateMode.DelayUnscaledTime;

		public float FuturePredictionRate
		{
			get
			{
				return futurePredictionRate;
			}
			set
			{
				futurePredictionRate = Mathf.Clamp01(value);
			}
		}

		public bool UpdateBoneScale
		{
			get
			{
				return updateBoneScale;
			}
			set
			{
				updateBoneScale = value;
			}
		}

		public int WorkerMaximumCount => JobsUtility.JobWorkerMaximumCount;

		public void ResetFixedUpdateCount()
		{
			fixedUpdateCount = 0;
		}

		public void AddFixedUpdateCount()
		{
			fixedUpdateCount++;
		}

		public UpdateMode GetUpdateMode()
		{
			return updateMode;
		}

		public void SetUpdateMode(UpdateMode mode)
		{
			updateMode = mode;
		}

		public UpdateLocation GetUpdateLocation()
		{
			return updateLocation;
		}

		public void SetUpdateLocation(UpdateLocation location)
		{
			updateLocation = location;
		}

		public void SetUpdatePerSecond(UpdateCount ucount)
		{
			updatePerSeccond = ucount;
		}
	}
}
