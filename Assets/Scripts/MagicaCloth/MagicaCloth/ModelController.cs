using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public class ModelController : MonoBehaviour
	{
		[SerializeField]
		private List<GameObject> characterList = new List<GameObject>();

		[SerializeField]
		private float slowTime = 0.1f;

		private bool slow;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void AnimatorAction(Action<Animator> act)
		{
			foreach (GameObject character in characterList)
			{
				if ((bool)character && character.activeInHierarchy)
				{
					Animator component = character.GetComponent<Animator>();
					if ((bool)component)
					{
						act(component);
					}
				}
			}
		}

		private void ClothAction(Action<BaseCloth> act)
		{
			foreach (GameObject character in characterList)
			{
				if (!character || !character.activeInHierarchy)
				{
					continue;
				}
				BaseCloth[] componentsInChildren = character.GetComponentsInChildren<BaseCloth>(includeInactive: true);
				if (componentsInChildren != null)
				{
					BaseCloth[] array = componentsInChildren;
					foreach (BaseCloth obj in array)
					{
						act(obj);
					}
				}
			}
		}

		public void OnNextButton()
		{
			AnimatorAction((Animator ani) =>
			{
				ani.SetTrigger("Next");
			});
		}

		public void OnBackButton()
		{
			AnimatorAction((Animator ani) =>
			{
				ani.SetTrigger("Back");
			});
		}

		public void OnSlowButton()
		{
			slow = !slow;
			float timeScale = (slow ? slowTime : 1f);
			AnimatorAction((Animator ani) =>
			{
				ani.speed = timeScale;
			});
			ClothAction((BaseCloth cloth) =>
			{
				cloth.SetTimeScale(timeScale);
			});
		}

		public void OnActiveButton()
		{
			ClothAction((BaseCloth cloth) =>
			{
				cloth.gameObject.SetActive(!cloth.gameObject.activeSelf);
			});
		}
	}
}
