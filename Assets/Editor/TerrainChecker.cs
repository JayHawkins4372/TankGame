/*
 * Author [Lopez-Sotelo,Jorge]
 * Date Created [12/08/2026]
 * Last Modified [12/08/2026]
 */

using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

//Checks terrains issues with the treebrush

using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

//Checks terrains issues with the treebrush

public class TerrainTreeChecker
{
    [MenuItem("Tools/Terrain/Remove Unused Tree Prototypes")]
    public static void RemoveUnused()
    {
        if (!EditorUtility.DisplayDialog("Remove unused tree slots",
            "Remove all tree prototype slots with zero painted instances across Assets? Painted trees will be preserved. Unused brush entries will be removed.", "Remove", "Cancel")) return;
        int removed = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:TerrainData", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TerrainData data = AssetDatabase.LoadAssetAtPath<TerrainData>(path);
            if (data == null) continue;
            var old = data.treePrototypes;
            var instances = data.treeInstances;
            var used = new bool[old.Length];
            bool invalid = false;
            foreach (var tree in instances)
            {
                if (tree.prototypeIndex < 0 || tree.prototypeIndex >= old.Length) { invalid = true; break; }
                used[tree.prototypeIndex] = true;
            }
            if (invalid) { Debug.LogWarning("Skipping invalid instance indices: " + path, data); continue; }
            var kept = new List<TreePrototype>();
            var map = new int[old.Length];
            for (int i = 0; i < old.Length; i++)
            {
                if (!used[i]) { Debug.Log("Removing unused slot " + i + " from " + path, data); continue; }
                map[i] = kept.Count;
                kept.Add(old[i]);
            }
            if (kept.Count == old.Length) continue;
            for (int i = 0; i < instances.Length; i++)
            {
                var tree = instances[i];
                tree.prototypeIndex = map[tree.prototypeIndex];
                instances[i] = tree;
            }
            Undo.RegisterCompleteObjectUndo(data, "Remove Unused Tree Prototypes");
            data.treeInstances = new TreeInstance[0];
            data.treePrototypes = kept.ToArray();
            data.SetTreeInstances(instances, false);
            data.RefreshPrototypes();
            EditorUtility.SetDirty(data);
            removed += old.Length - kept.Count;
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Removed unused tree slots: " + removed);
    }

    [MenuItem("Tools/Terrain/Scan Tree Issues")]
    public static void ScanTrees()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:TerrainData", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TerrainData data = AssetDatabase.LoadAssetAtPath<TerrainData>(path);
            if (data == null) continue;
            TreePrototype[] prototypes = data.treePrototypes;
            int[] counts = new int[prototypes.Length];
            foreach (TreeInstance tree in data.treeInstances)
                if (tree.prototypeIndex >= 0 && tree.prototypeIndex < counts.Length)
                    counts[tree.prototypeIndex]++;
            for (int i = 0; i < prototypes.Length; i++)
            {
                GameObject prefab = prototypes[i].prefab;
                string prefix = path + " | Index " + i + " | Painted instances: " + counts[i] + " | ";
                if (prefab == null)
                {
                    Debug.LogWarning(prefix + "Missing prefab", data);
                    continue;
                }
                bool valid = false;
                foreach (MeshRenderer renderer in prefab.GetComponentsInChildren<MeshRenderer>(true))
                {
                    MeshFilter filter = renderer.GetComponent<MeshFilter>();
                    if (renderer.enabled && filter != null && filter.sharedMesh != null) valid = true;
                    foreach (Material material in renderer.sharedMaterials)
                        if (material != null && material.shader != null &&
                            true)
                            Debug.Log(prefix + prefab.name + " | Current shader: " + material.shader.name, data);
                }
                if (!valid) Debug.LogWarning(prefix + prefab.name + " | No enabled MeshRenderer with mesh found", data);
            }
        }
        Debug.Log("Terrain scan complete. Shader messages are diagnostic only.");
    }

    [MenuItem("Tools/Terrain/Repair Tree Issues")]
    public static void RepairTrees()
    {
        GameObject replacement = Selection.activeObject as GameObject;
        if (replacement == null || !EditorUtility.IsPersistent(replacement) ||
            !PrefabUtility.IsPartOfPrefabAsset(replacement) || replacement.transform.parent != null)
        {
            EditorUtility.DisplayDialog("Select replacement", "Select a valid tree prefab asset in the Project window first. Run Scan Tree Issues to locate missing slots.", "OK");
            return;
        }
        bool valid = false;
        foreach (MeshRenderer renderer in replacement.GetComponentsInChildren<MeshRenderer>(true))
        {
            MeshFilter filter = renderer.GetComponent<MeshFilter>();
            if (renderer.enabled && filter != null && filter.sharedMesh != null) valid = true;
        }
        if (!valid) { Debug.LogError("Replacement has no enabled MeshRenderer with a mesh."); return; }
        int repaired = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:TerrainData", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TerrainData data = AssetDatabase.LoadAssetAtPath<TerrainData>(path);
            if (data == null) continue;
            TreePrototype[] prototypes = data.treePrototypes;
            bool changed = false;
            for (int i = 0; i < prototypes.Length; i++)
            {
                if (prototypes[i].prefab != null) continue;
                if (!EditorUtility.DisplayDialog("Repair missing tree", path + "\nIndex: " + i + "\nReplace with " + replacement.name + "? Existing painted instances will keep their index.", "Replace", "Skip")) continue;
                if (!changed) Undo.RegisterCompleteObjectUndo(data, "Repair Missing Tree Prefabs");
                prototypes[i].prefab = replacement;
                changed = true;
                repaired++;
            }
            if (!changed) continue;
            data.treePrototypes = prototypes;
            data.RefreshPrototypes();
            EditorUtility.SetDirty(data);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Saved repaired tree prototypes: " + repaired);
    }

    [MenuItem("Tools/Remove Houses From Terrain Trees")]
    public static void RemoveHouses()
    {
        string[] guids = AssetDatabase.FindAssets("t:TerrainData");

        int removed = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            TerrainData data =
                AssetDatabase.LoadAssetAtPath<TerrainData>(path);

            if (data == null)
                continue;

            TreePrototype[] oldPrototypes = data.treePrototypes;

            List<TreePrototype> newPrototypes =
                new List<TreePrototype>();

            List<TreeInstance> newInstances =
                new List<TreeInstance>();

            Dictionary<int, int> indexMap =
                new Dictionary<int, int>();

            for (int i = 0; i < oldPrototypes.Length; i++)
            {
                GameObject prefab = oldPrototypes[i].prefab;

                if (prefab != null &&
                    prefab.name.StartsWith("Home_"))
                {
                    Debug.Log("Removing " + prefab.name +
                              " from " + path, data);

                    removed++;
                    continue;
                }

                indexMap[i] = newPrototypes.Count;
                newPrototypes.Add(oldPrototypes[i]);
            }

            if (newPrototypes.Count == oldPrototypes.Length)
                continue;

            foreach (TreeInstance instance in data.treeInstances)
            {
                if (indexMap.TryGetValue(
                    instance.prototypeIndex, out int newIndex))
                {
                    TreeInstance updated = instance;
                    updated.prototypeIndex = newIndex;
                    newInstances.Add(updated);
                }
            }

            Undo.RegisterCompleteObjectUndo(
                data, "Remove House Prototypes");

            data.treeInstances = new TreeInstance[0];
            data.treePrototypes = newPrototypes.ToArray();
            data.SetTreeInstances(newInstances.ToArray(), false);

            EditorUtility.SetDirty(data);
        }

        AssetDatabase.SaveAssets();

        Debug.Log("Finished. Removed " + removed +
                  " house prototypes.");
    }
}