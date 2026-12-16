using System;
using System.Collections.Generic;

namespace MagicaCloth
{
	public class RuntimeStatus
	{
		private bool initStart;

		private bool init;

		private bool initError;

		private bool enable;

		private bool userEnable = true;

		private bool runtimeError;

		private bool dispose;

		private bool isActive;

		private bool isDirty;

		internal Action UpdateStatusAction;

		internal Action DisconnectedAction;

		internal Func<object> OwnerFunc;

		internal HashSet<RuntimeStatus> parentStatusSet { get; private set; } = new HashSet<RuntimeStatus>();

		internal HashSet<RuntimeStatus> childStatusSet { get; private set; } = new HashSet<RuntimeStatus>();

		public bool IsActive
		{
			get
			{
				if (isActive)
				{
					return !dispose;
				}
				return false;
			}
		}

		public bool IsInitStart => initStart;

		public bool IsInitComplete => init;

		public bool IsInitSuccess
		{
			get
			{
				if (init)
				{
					return !initError;
				}
				return false;
			}
		}

		public bool IsInitError
		{
			get
			{
				if (init)
				{
					return initError;
				}
				return false;
			}
		}

		public bool IsDispose => dispose;

		public bool IsDirty => isDirty;

		public void SetInitStart()
		{
			initStart = true;
		}

		public void SetInitComplete()
		{
			init = true;
		}

		public void SetInitError()
		{
			initError = true;
		}

		public bool SetEnable(bool sw)
		{
			bool result = enable != sw;
			enable = sw;
			return result;
		}

		public bool SetUserEnable(bool sw)
		{
			bool result = userEnable != sw;
			userEnable = sw;
			return result;
		}

		public bool SetRuntimeError(bool sw)
		{
			bool result = runtimeError != sw;
			runtimeError = sw;
			return result;
		}

		public void SetDispose()
		{
			dispose = true;
		}

		public void SetDirty()
		{
			isDirty = true;
		}

		public void ClearDirty()
		{
			isDirty = false;
		}

		public bool UpdateStatus()
		{
			if (dispose)
			{
				return false;
			}
			bool flag = init && !initError && enable && userEnable && !runtimeError && IsParentStatusActive();
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				flag = flag && CreateSingleton<MagicaPhysicsManager>.Instance.IsActive;
			}
			if (flag != isActive)
			{
				isActive = flag;
				UpdateStatusAction?.Invoke();
				foreach (RuntimeStatus item in childStatusSet)
				{
					item?.UpdateStatus();
				}
				return true;
			}
			return false;
		}

		public void AddParentStatus(RuntimeStatus status)
		{
			parentStatusSet.Add(status);
		}

		public void RemoveParentStatus(RuntimeStatus status)
		{
			parentStatusSet.Remove(status);
			parentStatusSet.Remove(null);
			if (parentStatusSet.Count == 0 && childStatusSet.Count == 0)
			{
				DisconnectedAction?.Invoke();
			}
		}

		public void AddChildStatus(RuntimeStatus status)
		{
			childStatusSet.Add(status);
		}

		public void RemoveChildStatus(RuntimeStatus status)
		{
			childStatusSet.Remove(status);
			childStatusSet.Remove(null);
			if (parentStatusSet.Count == 0 && childStatusSet.Count == 0)
			{
				DisconnectedAction?.Invoke();
			}
		}

		public void LinkParentStatus(RuntimeStatus parent)
		{
			AddParentStatus(parent);
			parent.AddChildStatus(this);
		}

		public void UnlinkParentStatus(RuntimeStatus parent)
		{
			RemoveParentStatus(parent);
			parent.RemoveChildStatus(this);
		}

		private bool IsParentStatusActive()
		{
			if (parentStatusSet.Count == 0)
			{
				return true;
			}
			foreach (RuntimeStatus item in parentStatusSet)
			{
				if (item != null && item.IsActive)
				{
					return true;
				}
			}
			return false;
		}
	}
}
