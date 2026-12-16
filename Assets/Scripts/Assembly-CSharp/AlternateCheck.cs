using UnityEngine;
using UnityEngine.Events;

public class AlternateCheck : MonoBehaviour
{
	public UnityEvent ev;

	[SerializeField]
	private bool onAwake;

	private bool alternate;

	private void Awake()
	{
		if (!(Void.instance == null))
		{
			alternate = Void.instance.alternate;
			if (onAwake)
			{
				TriggerEvent();
			}
		}
	}

	public void TriggerEvent()
	{
		if (alternate)
		{
			ev?.Invoke();
		}
	}
}
