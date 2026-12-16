using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Formats.Fbx.Exporter;
using UnityEngine;

// Exports selected prefabs/models/scene objects to binary .fbx with
// full skinned-mesh rig (bones, weights, bind poses).
// Output: <project>/ExportedFBX/<name>.fbx
public static class FbxExporter
{
	private const string DEFAULT_DIR = "ExportedFBX";

	[MenuItem("Tools/Export Selected to FBX")]
	private static void ExportSelected()
	{
		string root = Path.GetFullPath(Path.Combine(Application.dataPath, "..", DEFAULT_DIR));
		Directory.CreateDirectory(root);

		int ok = 0;
		foreach (Object sel in Selection.objects)
		{
			GameObject go = ResolveGameObject(sel);
			if (go == null)
			{
				continue;
			}
			string safe = string.Join("_", go.name.Split(Path.GetInvalidFileNameChars()));
			string path = Path.Combine(root, safe + ".fbx");
			try
			{
				ModelExporter.ExportObject(path, go);
				ok++;
				Debug.Log($"[FbxExporter] exported '{go.name}' -> {path}");
			}
			catch (System.Exception e)
			{
				Debug.LogWarning($"[FbxExporter] failed '{go.name}': {e.Message}");
			}
		}
		if (ok == 0)
		{
			EditorUtility.DisplayDialog("FBX Export", "No exportable objects in selection.\nSelect prefabs, model assets or scene objects.", "OK");
			return;
		}
		EditorUtility.RevealInFinder(root);
		Debug.Log($"[FbxExporter] done: {ok} file(s) in {root}");
	}

	// AssetRipper inlines characters into scenes (no prefabs). This scans the
	// ACTIVE scene for SkinnedMeshRenderers, groups them by shared skeleton
	// and exports each character root to its own .fbx.
	[MenuItem("Tools/Export Scene Characters to FBX")]
	private static void ExportSceneCharacters()
	{
		string root = Path.GetFullPath(Path.Combine(Application.dataPath, "..", DEFAULT_DIR));
		Directory.CreateDirectory(root);

		SkinnedMeshRenderer[] smrs = Object.FindObjectsOfType<SkinnedMeshRenderer>(true);
		List<GameObject> roots = new List<GameObject>();
		foreach (SkinnedMeshRenderer smr in smrs)
		{
			if (smr == null || smr.sharedMesh == null || smr.bones == null || smr.bones.Length == 0)
			{
				continue;
			}
			Transform t = smr.transform;
			// climb while the parent still contains this mesh AND all its bones
			while (t.parent != null && ContainsAll(t.parent, smr))
			{
				t = t.parent;
			}
			GameObject candidate = t.gameObject;
			bool dup = false;
			foreach (GameObject r in roots)
			{
				if (r == candidate || (r.transform.IsChildOf(candidate.transform) || candidate.transform.IsChildOf(r.transform)))
				{
					dup = true;
					break;
				}
			}
			if (!dup)
			{
				roots.Add(candidate);
			}
		}

		if (roots.Count == 0)
		{
			EditorUtility.DisplayDialog("FBX Export", "No skinned meshes found in the active scene.\nOpen the scene containing the character first.", "OK");
			return;
		}

		int ok = 0;
		foreach (GameObject go in roots)
		{
			string safe = string.Join("_", go.name.Split(Path.GetInvalidFileNameChars()));
			string path = Path.Combine(root, safe + ".fbx");
			try
			{
				ModelExporter.ExportObject(path, go);
				ok++;
				Debug.Log($"[FbxExporter] exported '{GetPath(go.transform)}' -> {path}");
			}
			catch (System.Exception e)
			{
				Debug.LogWarning($"[FbxExporter] failed '{go.name}': {e.Message}");
			}
		}
		EditorUtility.RevealInFinder(root);
		Debug.Log($"[FbxExporter] scene export done: {ok}/{roots.Count} -> {root}");
	}

	private static bool ContainsAll(Transform parent, SkinnedMeshRenderer smr)
	{
		foreach (Transform bone in smr.bones)
		{
			if (bone == null)
			{
				return false;
			}
			Transform b = bone;
			bool found = false;
			while (b != null)
			{
				if (b == parent) { found = true; break; }
				b = b.parent;
			}
			if (!found)
			{
				return false;
			}
		}
		return true;
	}

	private static string GetPath(Transform t)
	{
		string p = t.name;
		while (t.parent != null) { t = t.parent; p = t.name + "/" + p; }
		return p;
	}

	private static GameObject ResolveGameObject(Object sel)
	{
		GameObject go = sel as GameObject;
		if (go != null)
		{
			// Scene object or prefab asset both work with ExportObject.
			return go;
		}
		// .asset file containing a GameObject (AssetRipper sometimes wraps
		// meshes/prefabs this way) — try loading sub-assets.
		string path = AssetDatabase.GetAssetPath(sel);
		if (!string.IsNullOrEmpty(path))
		{
			foreach (Object sub in AssetDatabase.LoadAllAssetsAtPath(path))
			{
				GameObject g = sub as GameObject;
				if (g != null)
				{
					return g;
				}
			}
		}
		return null;
	}
}
