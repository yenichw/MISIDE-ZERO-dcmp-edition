using System;
using UnityEngine;

namespace MagicaCloth
{
	[AddComponentMenu("MagicaCloth/MagicaAreaWind")]
	public class MagicaAreaWind : WindComponent
	{
		[SerializeField]
		private PhysicsManagerWindData.ShapeType shapeType;

		[SerializeField]
		private bool isAddition;

		public PhysicsManagerWindData.ShapeType ShapeType
		{
			get
			{
				return shapeType;
			}
			set
			{
				shapeType = value;
				status.SetDirty();
			}
		}

		public bool Addition
		{
			get
			{
				return isAddition;
			}
			set
			{
				isAddition = value;
				status.SetDirty();
			}
		}

		public override ComponentType GetComponentType()
		{
			return ComponentType.AreaWind;
		}

		public override PhysicsManagerWindData.WindType GetWindType()
		{
			return PhysicsManagerWindData.WindType.Area;
		}

		public override PhysicsManagerWindData.ShapeType GetShapeType()
		{
			return shapeType;
		}

		public override PhysicsManagerWindData.DirectionType GetDirectionType()
		{
			if (shapeType == PhysicsManagerWindData.ShapeType.Box)
			{
				return PhysicsManagerWindData.DirectionType.OneDirection;
			}
			return directionType;
		}

		public override bool IsAddition()
		{
			return isAddition;
		}

		public override Vector3 GetAreaSize()
		{
			if (shapeType == PhysicsManagerWindData.ShapeType.Box)
			{
				return areaSize;
			}
			if (shapeType == PhysicsManagerWindData.ShapeType.Sphere)
			{
				return new Vector3(areaRadius, areaRadius, areaRadius);
			}
			Debug.LogError("Invalid wind shape type!");
			return Vector3.zero;
		}

		public override float GetAreaVolume()
		{
			if (shapeType == PhysicsManagerWindData.ShapeType.Box)
			{
				return areaSize.x * 2f * (areaSize.y * 2f) * (areaSize.z * 2f);
			}
			if (shapeType == PhysicsManagerWindData.ShapeType.Sphere)
			{
				return 1.3333334f * areaRadius * areaRadius * areaRadius * MathF.PI;
			}
			Debug.LogError("Invalid wind volume!");
			return 0f;
		}

		public override float GetAreaLength()
		{
			Vector3 vector = GetAreaSize();
			if (shapeType != PhysicsManagerWindData.ShapeType.Sphere)
			{
				return vector.magnitude;
			}
			return vector.x;
		}

		protected override void ResetParams()
		{
			main = 5f;
			turbulence = 1f;
			frequency = 1f;
			areaSize = new Vector3(5f, 5f, 5f);
			directionAngleX = 0f;
			directionAngleY = 0f;
			directionType = PhysicsManagerWindData.DirectionType.OneDirection;
			attenuation.SetParam(1f, 1f, useEval: false);
		}
	}
}
