using System;
using System.Collections.Generic;
using UnityEngine;

namespace EPOOutline
{
	[ExecuteAlways]
	public class Outlinable : MonoBehaviour
	{
		[Serializable]
		public class OutlineProperties
		{
			[SerializeField]
			private bool enabled = true;

			[SerializeField]
			private Color color = Color.yellow;

			[SerializeField]
			[Range(0f, 1f)]
			private float dilateShift = 1f;

			[SerializeField]
			[Range(0f, 1f)]
			private float blurShift = 1f;

			[SerializeField]
			[SerializedPassInfo("Fill style", "Hidden/EPO/Fill/")]
			private SerializedPass fillPass = new SerializedPass();

			public bool Enabled
			{
				get
				{
					return enabled;
				}
				set
				{
					enabled = value;
				}
			}

			public Color Color
			{
				get
				{
					return color;
				}
				set
				{
					color = value;
				}
			}

			public float DilateShift
			{
				get
				{
					return dilateShift;
				}
				set
				{
					dilateShift = value;
				}
			}

			public float BlurShift
			{
				get
				{
					return blurShift;
				}
				set
				{
					blurShift = value;
				}
			}

			public SerializedPass FillPass => fillPass;
		}

		private static HashSet<Outlinable> outlinables = new HashSet<Outlinable>();

		private List<GameObject> pendingListeners = new List<GameObject>();

		[SerializeField]
		private ComplexMaskingMode complexMaskingMode;

		[SerializeField]
		private OutlinableDrawingMode drawingMode = OutlinableDrawingMode.Normal;

		[SerializeField]
		private int outlineLayer;

		[SerializeField]
		private List<OutlineTarget> outlineTargets = new List<OutlineTarget>();

		[SerializeField]
		private RenderStyle renderStyle = RenderStyle.Single;

		[SerializeField]
		private OutlineProperties outlineParameters = new OutlineProperties();

		[SerializeField]
		private OutlineProperties backParameters = new OutlineProperties();

		[SerializeField]
		private OutlineProperties frontParameters = new OutlineProperties();

		public RenderStyle RenderStyle
		{
			get
			{
				return renderStyle;
			}
			set
			{
				renderStyle = value;
			}
		}

		public ComplexMaskingMode ComplexMaskingMode
		{
			get
			{
				return complexMaskingMode;
			}
			set
			{
				complexMaskingMode = value;
			}
		}

		public bool ComplexMaskingEnabled => complexMaskingMode != ComplexMaskingMode.None;

		public OutlinableDrawingMode DrawingMode
		{
			get
			{
				return drawingMode;
			}
			set
			{
				drawingMode = value;
			}
		}

		public int OutlineLayer
		{
			get
			{
				return outlineLayer;
			}
			set
			{
				outlineLayer = value;
			}
		}

		public IReadOnlyList<OutlineTarget> OutlineTargets => outlineTargets;

		public OutlineProperties OutlineParameters => outlineParameters;

		public OutlineProperties BackParameters => backParameters;

		public bool NeedFillMask
		{
			get
			{
				if ((drawingMode & OutlinableDrawingMode.Normal) == 0)
				{
					return false;
				}
				if (renderStyle == RenderStyle.FrontBack)
				{
					if (backParameters.Enabled)
					{
						return backParameters.FillPass.Material != null;
					}
					return false;
				}
				return false;
			}
		}

		public OutlineProperties FrontParameters => frontParameters;

		public bool IsObstacle => (drawingMode & OutlinableDrawingMode.Obstacle) != 0;

		public OutlineTarget this[int index]
		{
			get
			{
				return outlineTargets[index];
			}
			set
			{
				outlineTargets[index] = value;
				ValidateTargets();
			}
		}

		public bool TryAddTarget(OutlineTarget target)
		{
			outlineTargets.Add(target);
			ValidateTargets();
			return true;
		}

		public void RemoveTarget(OutlineTarget target)
		{
			outlineTargets.Remove(target);
		}

		private void Reset()
		{
			AddAllChildRenderersToRenderingList(RenderersAddingMode.MeshRenderer | RenderersAddingMode.SkinnedMeshRenderer | RenderersAddingMode.SpriteRenderer);
		}

		private void OnValidate()
		{
			outlineLayer = Mathf.Clamp(outlineLayer, 0, 63);
			ValidateTargets();
		}

		private void SubscribeToVisibilityChange(GameObject go)
		{
			TargetStateListener component = go.GetComponent<TargetStateListener>();
			if (component == null)
			{
				if (!pendingListeners.Contains(go))
				{
					pendingListeners.Add(go);
				}
			}
			else
			{
				component.OnVisibilityChanged -= UpdateVisibility;
				component.OnVisibilityChanged += UpdateVisibility;
				component.ForceUpdate();
			}
		}

		private void Update()
		{
			if (pendingListeners.Count <= 0)
			{
				return;
			}
			foreach (GameObject pendingListener in pendingListeners)
			{
				if (!(pendingListener == null))
				{
					TargetStateListener targetStateListener = pendingListener.GetComponent<TargetStateListener>();
					if (targetStateListener == null)
					{
						targetStateListener = pendingListener.AddComponent<TargetStateListener>();
					}
					targetStateListener.OnVisibilityChanged -= UpdateVisibility;
					targetStateListener.OnVisibilityChanged += UpdateVisibility;
					targetStateListener.ForceUpdate();
				}
			}
			pendingListeners.Clear();
		}

		private void UpdateVisibility()
		{
			if (!base.enabled)
			{
				outlinables.Remove(this);
				return;
			}
			outlineTargets.RemoveAll((OutlineTarget x) => x.renderer == null);
			foreach (OutlineTarget outlineTarget in OutlineTargets)
			{
				outlineTarget.IsVisible = outlineTarget.renderer.isVisible;
			}
			outlineTargets.RemoveAll((OutlineTarget x) => x.renderer == null);
			foreach (OutlineTarget outlineTarget2 in outlineTargets)
			{
				if (outlineTarget2.IsVisible)
				{
					outlinables.Add(this);
					return;
				}
			}
			outlinables.Remove(this);
		}

		private void OnEnable()
		{
			UpdateVisibility();
		}

		private void OnDisable()
		{
			outlinables.Remove(this);
		}

		private void Awake()
		{
			ValidateTargets();
		}

		private void ValidateTargets()
		{
			Dictionary<MeshRenderer, int> meshSubmeshCounts = new Dictionary<MeshRenderer, int>();
			outlineTargets.RemoveAll((OutlineTarget target) =>
			{
				if (target.renderer == null)
				{
					return true;
				}
				if (!(target.renderer is MeshRenderer meshRenderer))
				{
					return false;
				}
				if (!meshSubmeshCounts.TryGetValue(meshRenderer, out var value))
				{
					value = GetSubmeshCount(meshRenderer);
					meshSubmeshCounts.Add(meshRenderer, value);
				}
				return target.SubmeshIndex < 0 || target.SubmeshIndex >= value;
			});
			foreach (OutlineTarget outlineTarget in outlineTargets)
			{
				SubscribeToVisibilityChange(outlineTarget.renderer.gameObject);
			}
		}

		private void OnDestroy()
		{
			foreach (OutlineTarget outlineTarget in outlineTargets)
			{
				if (outlineTarget.renderer != null)
				{
					TargetStateListener component = outlineTarget.renderer.GetComponent<TargetStateListener>();
					if (component != null)
					{
						component.OnVisibilityChanged -= UpdateVisibility;
					}
				}
			}
			outlinables.Remove(this);
		}

		public static void GetAllActiveOutlinables(Camera camera, List<Outlinable> outlinablesList)
		{
			outlinablesList.Clear();
			foreach (Outlinable outlinable in outlinables)
			{
				outlinablesList.Add(outlinable);
			}
		}

		private int GetSubmeshCount(Renderer renderer)
		{
			if (renderer is MeshRenderer meshRenderer)
			{
				if (!meshRenderer.TryGetComponent<MeshFilter>(out var component) || component.sharedMesh == null)
				{
					return 0;
				}
				return Mathf.Min(meshRenderer.sharedMaterials.Length, component.sharedMesh.subMeshCount - meshRenderer.subMeshStartIndex);
			}
			if (renderer is SkinnedMeshRenderer)
			{
				return (renderer as SkinnedMeshRenderer).sharedMesh.subMeshCount;
			}
			return 1;
		}

		public void AddAllChildRenderersToRenderingList(RenderersAddingMode renderersAddingMode = RenderersAddingMode.All)
		{
			outlineTargets.Clear();
			Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in componentsInChildren)
			{
				if (MatchingMode(renderer, renderersAddingMode))
				{
					int submeshCount = GetSubmeshCount(renderer);
					for (int j = 0; j < submeshCount; j++)
					{
						outlineTargets.Add(new OutlineTarget(renderer, j));
					}
				}
			}
			ValidateTargets();
		}

		private bool MatchingMode(Renderer renderer, RenderersAddingMode mode)
		{
			if ((renderer is MeshRenderer || renderer is SkinnedMeshRenderer || renderer is SpriteRenderer || (mode & RenderersAddingMode.Others) == 0) && (!(renderer is MeshRenderer) || (mode & RenderersAddingMode.MeshRenderer) == 0) && (!(renderer is SpriteRenderer) || (mode & RenderersAddingMode.SpriteRenderer) == 0))
			{
				if (renderer is SkinnedMeshRenderer)
				{
					return (mode & RenderersAddingMode.SkinnedMeshRenderer) != 0;
				}
				return false;
			}
			return true;
		}
	}
}
