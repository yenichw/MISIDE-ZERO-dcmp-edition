using System;
using System.Collections.Generic;

namespace MagicaCloth
{
	public class PhysicsManagerComponent : PhysicsManagerAccess
	{
		private readonly HashSet<CoreComponent> componentSet = new HashSet<CoreComponent>();

		private HashSet<ParticleComponent> dataUpdateParticleSet = new HashSet<ParticleComponent>();

		public int ComponentCount => componentSet.Count;

		public override void Create()
		{
		}

		public override void Dispose()
		{
		}

		public List<CoreComponent> GetComponentList()
		{
			return new List<CoreComponent>(componentSet);
		}

		public void ComponentAction(Action<CoreComponent> act)
		{
			foreach (CoreComponent item in componentSet)
			{
				if (item != null)
				{
					act(item);
				}
			}
		}

		public void UpdateComponentStatus()
		{
			foreach (CoreComponent item in componentSet)
			{
				if (!(item == null) && item.Status.IsInitSuccess)
				{
					item.Status.UpdateStatus();
				}
			}
		}

		public void AddComponent(CoreComponent comp)
		{
			componentSet.Add(comp);
		}

		public void RemoveComponent(CoreComponent comp)
		{
			if (componentSet.Contains(comp))
			{
				componentSet.Remove(comp);
			}
		}

		internal void ReserveDataUpdateParticleComponent(ParticleComponent comp)
		{
			dataUpdateParticleSet.Add(comp);
		}

		internal void DataUpdateParticleComponent()
		{
			if (dataUpdateParticleSet.Count <= 0)
			{
				return;
			}
			foreach (ParticleComponent item in dataUpdateParticleSet)
			{
				item?.DataUpdate();
			}
			dataUpdateParticleSet.Clear();
		}
	}
}
