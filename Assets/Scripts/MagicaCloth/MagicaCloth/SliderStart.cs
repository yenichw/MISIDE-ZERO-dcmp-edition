using UnityEngine;
using UnityEngine.UI;

namespace MagicaCloth
{
	public class SliderStart : MonoBehaviour
	{
		[SerializeField]
		private Text text;

		[SerializeField]
		private string lable = "";

		[SerializeField]
		private string format = "0.00";

		private string formatString;

		private void Start()
		{
			formatString = "{0} ({1:" + format + "})";
			Slider component = GetComponent<Slider>();
			if ((bool)component)
			{
				component.onValueChanged.AddListener(OnChangeValue);
				float value = component.value;
				component.value = 0.001f;
				component.value = value;
			}
		}

		private void OnChangeValue(float value)
		{
			if ((bool)text)
			{
				text.text = string.Format(formatString, lable, value);
			}
		}
	}
}
