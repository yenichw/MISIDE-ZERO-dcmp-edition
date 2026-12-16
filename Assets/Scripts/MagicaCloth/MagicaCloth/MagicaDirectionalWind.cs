using UnityEngine;

namespace MagicaCloth
{
	[HelpURL("https://magicasoft.jp/directional-wind/")]
	[AddComponentMenu("MagicaCloth/MagicaDirectionalWind")]
	public class MagicaDirectionalWind : WindComponent
	{
		public override ComponentType GetComponentType()
		{
			return ComponentType.DirectionalWind;
		}

		public override PhysicsManagerWindData.WindType GetWindType()
		{
			return PhysicsManagerWindData.WindType.Direction;
		}

		public override PhysicsManagerWindData.ShapeType GetShapeType()
		{
			return PhysicsManagerWindData.ShapeType.Box;
		}

		public override PhysicsManagerWindData.DirectionType GetDirectionType()
		{
			return PhysicsManagerWindData.DirectionType.OneDirection;
		}

		public override bool IsAddition()
		{
			return false;
		}

		public override Vector3 GetAreaSize()
		{
			return new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		}

		public override float GetAreaVolume()
		{
			return 100000000f;
		}

		public override float GetAreaLength()
		{
			return float.MaxValue;
		}

		protected override void ResetParams()
		{
			main = 5f;
			turbulence = 1f;
			frequency = 1f;
			areaSize = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
			directionAngleX = 0f;
			directionAngleY = 0f;
			directionType = PhysicsManagerWindData.DirectionType.OneDirection;
			attenuation.SetParam(1f, 1f, useEval: false);
		}
	}
}
