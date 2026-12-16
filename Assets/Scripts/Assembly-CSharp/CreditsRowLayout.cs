using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class CreditsRowLayout : MonoBehaviour
{
	private sealed class Row
	{
		public Text Name;

		public readonly List<Role> Roles = new List<Role>();
	}

	private struct Role
	{
		public Text Label;

		public Vector3 Scale;

		public float Top;
	}

	private static readonly string[] RowNames = new string[6] { "Kojo", "Aashen", "Chris", "Nugget", "Jer", "Nick" };

	private const float Gap = 55f;

	private const float ViewportInset = 6f;

	private readonly List<Row> rows = new List<Row>();

	private RectTransform viewport;

	private void Awake()
	{
		ScrollRect componentInParent = GetComponentInParent<ScrollRect>();
		viewport = ((componentInParent != null) ? componentInParent.viewport : null);
		Transform[] componentsInChildren = GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform in componentsInChildren)
		{
			if (Array.IndexOf(RowNames, transform.name) < 0 || !transform.TryGetComponent<Text>(out var component))
			{
				continue;
			}
			Row row = new Row
			{
				Name = component
			};
			foreach (Transform item in transform)
			{
				if (item.TryGetComponent<Text>(out var component2))
				{
					RectTransform rectTransform = component2.rectTransform;
					row.Roles.Add(new Role
					{
						Label = component2,
						Scale = rectTransform.localScale,
						Top = rectTransform.localPosition.y + rectTransform.rect.yMax * rectTransform.localScale.y
					});
				}
			}
			rows.Add(row);
		}
	}

	private void LateUpdate()
	{
		foreach (Row row in rows)
		{
			RectTransform rectTransform = row.Name.rectTransform;
			float num = rectTransform.rect.xMin + row.Name.preferredWidth;
			float num2 = 1f;
			if (viewport != null && row.Roles.Count > 0)
			{
				Vector3 position = viewport.TransformPoint(viewport.rect.xMax - 6f, viewport.rect.center.y, 0f);
				float num3 = rectTransform.InverseTransformPoint(position).x - num;
				float num4 = 0f;
				foreach (Role role in row.Roles)
				{
					num4 += 55f + role.Label.preferredWidth * role.Scale.x;
				}
				num2 = Mathf.Clamp01(num3 / num4);
			}
			foreach (Role role2 in row.Roles)
			{
				RectTransform rectTransform2 = role2.Label.rectTransform;
				Vector3 vector = new Vector3(role2.Scale.x * num2, role2.Scale.y * num2, role2.Scale.z);
				Vector3 localPosition = rectTransform2.localPosition;
				num += 55f * num2;
				localPosition.x = num - rectTransform2.rect.xMin * vector.x;
				localPosition.y = role2.Top - rectTransform2.rect.yMax * vector.y;
				if (rectTransform2.localScale != vector)
				{
					rectTransform2.localScale = vector;
				}
				if (rectTransform2.localPosition != localPosition)
				{
					rectTransform2.localPosition = localPosition;
				}
				num += role2.Label.preferredWidth * vector.x;
			}
		}
	}
}
