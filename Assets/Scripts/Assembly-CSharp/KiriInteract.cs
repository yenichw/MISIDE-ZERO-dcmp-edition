using UnityEngine;
using UnityEngine.EventSystems;

public class KiriInteract : MonoBehaviour
{
	public float interactRange = 3f;

	public Transform kiriRayOrigin;

	public LayerMask interactLayer;

	public PlayerCursor cursor;

	private OutlineObject lastOutline;

	private bool active = true;

	public bool CanPerformInteract
	{
		get
		{
			if (!active || !base.isActiveAndEnabled || kiriRayOrigin == null || (PlayerManager.instance != null && PlayerManager.instance.pause != null && PlayerManager.instance.pause.isPaused))
			{
				return false;
			}
			if (Physics.Raycast(kiriRayOrigin.position, kiriRayOrigin.forward, out var hitInfo, interactRange, interactLayer))
			{
				return hitInfo.collider.GetComponent<EInteract>() != null;
			}
			return false;
		}
	}

	private void Start()
	{
		if (cursor == null)
		{
			cursor = GetComponentInChildren<PlayerCursor>();
		}
	}

	private void Update()
	{
		if (!active || (PlayerManager.instance != null && PlayerManager.instance.pause != null && PlayerManager.instance.pause.isPaused))
		{
			if (lastOutline != null)
			{
				lastOutline.DisableOutline();
				lastOutline = null;
			}
			return;
		}
		if (Physics.Raycast(new Ray(kiriRayOrigin.position, kiriRayOrigin.forward), out var hitInfo, interactRange, interactLayer))
		{
			InteractManager component = hitInfo.collider.GetComponent<InteractManager>();
			OutlineObject outlineObject = ((component != null) ? component.outline : null);
			cursor.Fill();
			if (outlineObject != lastOutline)
			{
				if (lastOutline != null)
				{
					lastOutline.DisableOutline();
				}
				if (outlineObject != null)
				{
					outlineObject.EnableOutline(outlineObject.outlineColor);
				}
				lastOutline = outlineObject;
			}
		}
		else if (lastOutline != null)
		{
			lastOutline.DisableOutline();
			lastOutline = null;
		}
		else
		{
			cursor.Fade();
		}
		if ((Input.GetKeyDown(KeyCode.E) || (Input.touchCount == 0 && Input.GetKeyDown(KeyCode.Mouse0) && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()))) && Physics.Raycast(new Ray(kiriRayOrigin.position, kiriRayOrigin.forward), out var hitInfo2, interactRange, interactLayer))
		{
			hitInfo2.collider.GetComponent<EInteract>()?.EInteract();
		}
		if (Input.GetKeyDown(KeyCode.Q) && Physics.Raycast(new Ray(kiriRayOrigin.position, kiriRayOrigin.forward), out var hitInfo3, interactRange, interactLayer))
		{
			hitInfo3.collider.GetComponent<QInteract>()?.QInteract();
		}
	}

	public void PerformInteract()
	{
		if (CanPerformInteract && Physics.Raycast(new Ray(kiriRayOrigin.position, kiriRayOrigin.forward), out var hitInfo, interactRange, interactLayer))
		{
			hitInfo.collider.GetComponent<EInteract>()?.EInteract();
		}
	}

	public void ToggleInteract(bool enable)
	{
		cursor.Toggle(enable);
		active = enable;
	}
}
