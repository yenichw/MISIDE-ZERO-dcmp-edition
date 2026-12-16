using UnityEngine;

public class InteractManager : MonoBehaviour
{
	public GameObject targetObj;

	public bool availableOnAwake = true;

	[SerializeField]
	private bool retainObj;

	[SerializeField]
	private int normalLayerIndex;

	[SerializeField]
	private int interactLayerIndex = 15;

	[HideInInspector]
	public OutlineObject outline;

	[HideInInspector]
	public bool active;

	private InteractiveIcon icon;

	private GameObject target
	{
		get
		{
			if (!targetObj)
			{
				return base.gameObject;
			}
			return targetObj;
		}
	}

	private void Awake()
	{
		outline = target.GetComponent<OutlineObject>();
		icon = target.GetComponentInChildren<InteractiveIcon>();
		if (availableOnAwake)
		{
			base.gameObject.layer = interactLayerIndex;
		}
		else
		{
			base.gameObject.layer = normalLayerIndex;
		}
	}

	public void ToggleInteractive(bool enable)
	{
		active = enable;
		base.gameObject.layer = (enable ? interactLayerIndex : normalLayerIndex);
		if ((bool)outline && !enable)
		{
			outline.ToggleOutline(enable);
		}
		if ((bool)icon)
		{
			icon.ToggleIcon(enable);
		}
	}

	public void DestroyInteractive(bool trueDestroy = true)
	{
		ToggleInteractive(enable: false);
		if (!retainObj)
		{
			if ((bool)outline)
			{
				Object.Destroy(outline, outline.lerpDuration);
			}
			if ((bool)icon)
			{
				Object.Destroy(icon, icon.fadeSpeed);
			}
			Collider[] components = GetComponents<Collider>();
			for (int i = 0; i < components.Length; i++)
			{
				Object.Destroy(components[i]);
			}
		}
		if (!trueDestroy)
		{
			return;
		}
		EInteract[] components2 = GetComponents<EInteract>();
		if (components2 != null)
		{
			EInteract[] array = components2;
			for (int i = 0; i < array.Length; i++)
			{
				Object.Destroy(array[i] as Component);
			}
		}
		QInteract[] components3 = GetComponents<QInteract>();
		if (components3 != null)
		{
			QInteract[] array2 = components3;
			for (int i = 0; i < array2.Length; i++)
			{
				Object.Destroy(array2[i] as Component);
			}
		}
		Rigidbody component = GetComponent<Rigidbody>();
		if ((bool)component)
		{
			Object.Destroy(component);
		}
		Object.Destroy(this, 5f);
	}
}
