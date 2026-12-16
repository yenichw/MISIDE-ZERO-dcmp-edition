using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Expressions : MonoBehaviour
{
	private HashSet<string> allExpressionShapes = new HashSet<string>();

	[Header("References")]
	public SkinnedMeshRenderer headRenderer;

	public ExpressionAddonController overlayController;

	[Header("Expressions")]
	public List<Expression> expressionLibrary;

	[HideInInspector]
	public string currentExpression;

	public bool expressionPaused;

	public string baseExpression;

	[Tooltip("The index of emotion at which to start with (starts at 0).")]
	public string startEmotion;

	public bool playStartEmotion;

	[SerializeField]
	private float lerpSpeed = 5f;

	private Dictionary<string, float> currentValues = new Dictionary<string, float>();

	private readonly Dictionary<string, float> targetValues = new Dictionary<string, float>();

	private readonly Dictionary<string, int> blendShapeIndices = new Dictionary<string, int>();

	private Mesh cachedMesh;

	private int cachedBlendShapeCount;

	private void Start()
	{
		ClearAll();
		if (headRenderer == null || expressionLibrary == null)
		{
			return;
		}
		foreach (Expression item in expressionLibrary)
		{
			if (item == null || item.targets == null)
			{
				continue;
			}
			foreach (BlendshapeTarget target in item.targets)
			{
				if (target != null && !string.IsNullOrEmpty(target.shapeName))
				{
					allExpressionShapes.Add(target.shapeName);
				}
			}
		}
		foreach (string allExpressionShape in allExpressionShapes)
		{
			if (!currentValues.ContainsKey(allExpressionShape))
			{
				currentValues[allExpressionShape] = 0f;
			}
		}
		if (playStartEmotion && startEmotion != null)
		{
			PlayExpression(startEmotion);
		}
	}

	private void LateUpdate()
	{
		if (!string.IsNullOrEmpty(currentExpression) && !expressionPaused)
		{
			LerpExpression(currentExpression);
		}
	}

	public void PlayExpression(string name)
	{
		currentExpression = name;
		if ((bool)overlayController)
		{
			overlayController.ApplyAddon(name);
		}
	}

	private void LerpExpression(string name)
	{
		if (headRenderer == null || expressionLibrary == null)
		{
			return;
		}
		Mesh sharedMesh = headRenderer.sharedMesh;
		if (sharedMesh == null)
		{
			return;
		}
		Expression expression = FindExpression(name);
		if (expression == null)
		{
			return;
		}
		targetValues.Clear();
		foreach (string allExpressionShape in allExpressionShapes)
		{
			targetValues[allExpressionShape] = 0f;
		}
		if (expression.targets != null)
		{
			foreach (BlendshapeTarget target in expression.targets)
			{
				if (target != null && !string.IsNullOrEmpty(target.shapeName))
				{
					targetValues[target.shapeName] = target.weight;
				}
			}
		}
		PrepareMeshCache(sharedMesh);
		foreach (string allExpressionShape2 in allExpressionShapes)
		{
			int blendShapeIndex = GetBlendShapeIndex(allExpressionShape2);
			if (blendShapeIndex != -1)
			{
				float a = currentValues[allExpressionShape2];
				float b = targetValues[allExpressionShape2];
				float value = Mathf.Lerp(a, b, Time.deltaTime * lerpSpeed);
				currentValues[allExpressionShape2] = value;
				headRenderer.SetBlendShapeWeight(blendShapeIndex, value);
			}
		}
	}

	public void ApplyExpression(string name)
	{
		if (headRenderer == null || expressionLibrary == null)
		{
			return;
		}
		Mesh sharedMesh = headRenderer.sharedMesh;
		if (sharedMesh == null)
		{
			return;
		}
		Expression expression = FindExpression(name);
		if (expression == null)
		{
			Debug.LogWarning("Expression not found: " + name);
			return;
		}
		PrepareMeshCache(sharedMesh);
		foreach (string allExpressionShape in allExpressionShapes)
		{
			int blendShapeIndex = GetBlendShapeIndex(allExpressionShape);
			if (blendShapeIndex != -1)
			{
				headRenderer.SetBlendShapeWeight(blendShapeIndex, 0f);
			}
		}
		if (expression.targets == null)
		{
			return;
		}
		foreach (BlendshapeTarget target in expression.targets)
		{
			if (target != null && !string.IsNullOrEmpty(target.shapeName))
			{
				int blendShapeIndex2 = GetBlendShapeIndex(target.shapeName);
				if (blendShapeIndex2 == -1)
				{
					Debug.LogWarning("Blendshape not found: " + target.shapeName);
				}
				else
				{
					headRenderer.SetBlendShapeWeight(blendShapeIndex2, target.weight);
				}
			}
		}
	}

	private Expression FindExpression(string name)
	{
		for (int i = 0; i < expressionLibrary.Count; i++)
		{
			Expression expression = expressionLibrary[i];
			if (expression != null && expression.expressionName == name)
			{
				return expression;
			}
		}
		return null;
	}

	private void PrepareMeshCache(Mesh mesh)
	{
		if (!(cachedMesh == mesh) || cachedBlendShapeCount != mesh.blendShapeCount)
		{
			cachedMesh = mesh;
			cachedBlendShapeCount = mesh.blendShapeCount;
			blendShapeIndices.Clear();
		}
	}

	private int GetBlendShapeIndex(string shape)
	{
		if (!blendShapeIndices.TryGetValue(shape, out var value))
		{
			value = cachedMesh.GetBlendShapeIndex(shape);
			blendShapeIndices.Add(shape, value);
		}
		return value;
	}

	public void PlayExpressionForSeconds(string name, float seconds)
	{
		StopAllCoroutines();
		StartCoroutine(ExpressionRoutine(name, seconds));
	}

	private IEnumerator ExpressionRoutine(string name, float seconds)
	{
		string previous = currentExpression;
		currentExpression = name;
		float timer = 0f;
		while (timer < seconds)
		{
			LerpExpression(name);
			timer += Time.deltaTime;
			yield return null;
		}
		if (!string.IsNullOrEmpty(previous))
		{
			currentExpression = previous;
		}
		else
		{
			ClearAll();
		}
	}

	public void ClearAll()
	{
		foreach (string allExpressionShape in allExpressionShapes)
		{
			currentValues[allExpressionShape] = 0f;
		}
		if (headRenderer != null && headRenderer.sharedMesh != null)
		{
			int blendShapeCount = headRenderer.sharedMesh.blendShapeCount;
			for (int i = 0; i < blendShapeCount; i++)
			{
				headRenderer.SetBlendShapeWeight(i, 0f);
			}
		}
		if (baseExpression != null)
		{
			PlayExpression(baseExpression);
			return;
		}
		if ((bool)overlayController)
		{
			overlayController.ClearAddon();
		}
		PlayExpression(null);
	}
}
