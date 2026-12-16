using System.Collections.Generic;
using Coffee.UIEffects;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIButtonCore : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	private UIManager ui;

	[Header("Child Components")]
	public List<Graphic> graphic;

	[Header("Audio")]
	public AudioClip hoverSound;

	public AudioClip clickSound;

	public AudioSource audioSource;

	[Header("Visuals")]
	public UIShadow shadow;

	public UIShiny shiny;

	public Graphic targetGraphic;

	public TMP_Text text;

	[Header("Colors")]
	public Color normalShadowColor;

	public Color hoverShadowColor = Color.white;

	public float disabledAlpha = 0.5f;

	[Header("Events")]
	public bool on = true;

	public UnityEvent onClick;

	private Color originalAlpha;

	private Button button;

	private void Awake()
	{
		ui = Object.FindObjectOfType<UIManager>();
		if (audioSource == null)
		{
			audioSource = ui.GetComponent<AudioSource>();
		}
		if (targetGraphic != null)
		{
			originalAlpha = targetGraphic.color;
		}
		if (shiny == null)
		{
			GetComponentInChildren<UIShiny>();
		}
		if (targetGraphic == null)
		{
			GetComponent<Graphic>();
		}
		if (shadow != null)
		{
			normalShadowColor = shadow.effectColor;
		}
		if (button == null)
		{
			button = GetComponent<Button>();
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (on)
		{
			if (hoverSound != null && audioSource != null)
			{
				audioSource.PlayOneShot(hoverSound);
			}
			if (shadow != null)
			{
				shadow.effectColor = hoverShadowColor;
			}
			if (shiny != null)
			{
				shiny.Play();
			}
			if (targetGraphic != null)
			{
				Color color = targetGraphic.color;
				color.a = 1f;
				targetGraphic.color = color;
			}
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (on)
		{
			if (shadow != null)
			{
				shadow.effectColor = normalShadowColor;
			}
			if (targetGraphic != null)
			{
				targetGraphic.color = originalAlpha;
			}
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (on)
		{
			if (clickSound != null && audioSource != null)
			{
				audioSource.PlayOneShot(clickSound);
			}
			onClick?.Invoke();
		}
	}

	public void RefreshCache()
	{
		if (targetGraphic != null)
		{
			originalAlpha = targetGraphic.color;
		}
		if (shadow != null)
		{
			normalShadowColor = shadow.effectColor;
		}
	}

	public void SetAlphaAll(float alpha)
	{
		foreach (Graphic item in graphic)
		{
			if (item != null)
			{
				Color color = item.color;
				color.a = alpha;
				item.color = color;
			}
		}
	}

	public void DisableButton()
	{
		if (shadow != null)
		{
			shadow.enabled = false;
		}
		button.interactable = false;
		SetAlphaAll(disabledAlpha);
		on = false;
	}

	public void EnableButton()
	{
		on = true;
		SetAlphaAll(1f);
		button.interactable = true;
		if (shadow != null)
		{
			shadow.enabled = true;
		}
	}

	public void PlaySound(bool click)
	{
		if (click)
		{
			audioSource.PlayOneShot(clickSound);
		}
		else
		{
			audioSource.PlayOneShot(hoverSound);
		}
	}
}
