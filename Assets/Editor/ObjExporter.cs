using System.Collections.Generic;
using System.IO;
using Pinwheel.MeshToFile;
using UnityEditor;
using UnityEngine;

// Batch OBJ exporter for AssetRipper projects. MeshToFile's window only
// accepts scene MeshFilters, but ripped meshes live in .asset files —
// this handles Mesh assets, Model assets (all sub-meshes) and prefabs.
public static class ObjExporter
{
	private const string DEFAULT_DIR = "ExportedOBJ";

	[MenuItem("Tools/Export Selected to OBJ")]
	private static void ExportSelected()
	{
		string root = Path.GetFullPath(Path.Combine(Application.dataPath, "..", DEFAULT_DIR));
		Directory.CreateDirectory(root);

		HashSet<Mesh> meshes = new HashSet<Mesh>();
		foreach (Object sel in Selection.objects)
		{
			CollectMeshes(sel, meshes);
		}

		if (meshes.Count == 0)
		{
			EditorUtility.DisplayDialog("OBJ Export", "No meshes found in selection.\nSelect .asset meshes, models or prefabs.", "OK");
			return;
		}

		int ok = 0;
		foreach (Mesh mesh in meshes)
		{
			if (mesh == null)
			{
				continue;
			}
			string safe = string.Join("_", mesh.name.Split(Path.GetInvalidFileNameChars()));
			try
			{
				// MeshSaver expects a DIRECTORY; the file name comes from the mesh name.
				MeshSaver.Save(mesh, null, root, safe, MeshSaver.FileType.Obj);
				ok++;
			}
			catch (System.Exception e)
			{
				Debug.LogWarning($"[ObjExporter] failed '{mesh.name}': {e.Message}");
			}
		}
		AssetDatabase.Refresh();
		EditorUtility.RevealInFinder(root);
		Debug.Log($"[ObjExporter] exported {ok}/{meshes.Count} meshes to {root}");
	}

	[MenuItem("Tools/Export ALL Meshes to OBJ")]
	private static void ExportAll()
	{
		Selection.objects = new Object[0];
		string[] guids = AssetDatabase.FindAssets("t:Mesh");
		List<Object> sel = new List<Object>();
		foreach (string g in guids)
		{
			sel.Add(AssetDatabase.LoadAssetAtPath<Object>(AssetDatabase.GUIDToAssetPath(g)));
		}
		Selection.objects = sel.ToArray();
		ExportSelected();
	}

	private static void CollectMeshes(Object obj, HashSet<Mesh> meshes)
	{
		if (obj == null)
		{
			return;
		}
		Mesh mesh = obj as Mesh;
		if (mesh != null)
		{
			meshes.Add(mesh);
			return;
		}
		GameObject go = obj as GameObject;
		if (go != null)
		{
			foreach (MeshFilter mf in go.GetComponentsInChildren<MeshFilter>(true))
			{
				if (mf.sharedMesh != null)
				{
					meshes.Add(mf.sharedMesh);
				}
			}
			foreach (SkinnedMeshRenderer smr in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
			{
				if (smr.sharedMesh != null)
				{
					meshes.Add(smr.sharedMesh);
				}
			}
			return;
		}
		// Model/prefab asset: pull every sub-asset (meshes, etc.)
		string path = AssetDatabase.GetAssetPath(obj);
		if (!string.IsNullOrEmpty(path))
		{
			foreach (Object sub in AssetDatabase.LoadAllAssetsAtPath(path))
			{
				Mesh m = sub as Mesh;
				if (m != null)
				{
					meshes.Add(m);
				}
			}
		}
	}
}
