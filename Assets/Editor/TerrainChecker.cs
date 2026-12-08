using UnityEngine;
using UnityEditor;

public class TerrainTreeChecker
{
    [MenuItem("Tools/Check Terrain Trees")]
    public static void CheckTrees()
    {
        string[] guids = AssetDatabase.FindAssets("t:TerrainData");

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            TerrainData data =
                AssetDatabase.LoadAssetAtPath<TerrainData>(path);

            if (data == null)
                continue;

            foreach (TreePrototype tree in data.treePrototypes)
            {
                if (tree.prefab != null)
                {
                    Debug.Log(
                        "Terrain: " + path +
                        " | Tree: " + tree.prefab.name,
                        data
                    );
                }
            }
        }
    }
}
