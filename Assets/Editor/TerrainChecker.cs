/*
 * Author [Lopez-Sotelo,Jorge]
 * Date Created [12/08/2026]
 * Last Modified [12/08/2026]
 */
   
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

//Checks terrains issues with the treebrush

public class TerrainTreeChecker
{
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