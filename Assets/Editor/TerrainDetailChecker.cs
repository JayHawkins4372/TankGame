
using UnityEngine;
using UnityEditor;

public class TerrainDetailChecker
{
    [MenuItem("Tools/Terrain/Scan Detail Issues")]
    public static void ScanDetails()
    {
        string[] guids =
            AssetDatabase.FindAssets("t:TerrainData");

        int issues = 0;

        foreach (string guid in guids)
        {
            string path =
                AssetDatabase.GUIDToAssetPath(guid);

            TerrainData data =
                AssetDatabase.LoadAssetAtPath<TerrainData>(path);

            if (data == null)
                continue;

            DetailPrototype[] details = data.detailPrototypes;

            for (int i = 0; i < details.Length; i++)
            {
                DetailPrototype detail = details[i];

                if (detail.usePrototypeMesh)
                {
                    if (detail.prototype == null)
                    {
                        Debug.LogError(
                            path + " | Detail " + i +
                            " | Missing mesh prefab", data);

                        issues++;
                    }

                    continue;
                }

                Texture2D texture = detail.prototypeTexture;

                if (texture == null)
                {
                    Debug.LogError(
                        path + " | Detail " + i +
                        " | Missing detail texture", data);

                    issues++;
                    continue;
                }

                if (!texture.isReadable)
                {
                    Debug.LogWarning(
                        path + " | Detail " + i +
                        " | " + texture.name +
                        " | Read/Write disabled", texture);

                    issues++;
                }
            }
        }

        Debug.Log("Detail scan complete. Issues: " + issues);
    }

    [MenuItem("Tools/Terrain/Fix Detail Texture Read Write")]
    public static void FixReadWrite()
    {
        string[] guids =
            AssetDatabase.FindAssets("t:TerrainData");

        int fixedCount = 0;

        foreach (string guid in guids)
        {
            TerrainData data =
                AssetDatabase.LoadAssetAtPath<TerrainData>(
                    AssetDatabase.GUIDToAssetPath(guid));

            if (data == null)
                continue;

            foreach (DetailPrototype detail in data.detailPrototypes)
            {
                Texture2D texture = detail.prototypeTexture;

                if (texture == null || texture.isReadable)
                    continue;

                string path = AssetDatabase.GetAssetPath(texture);

                TextureImporter importer =
                    AssetImporter.GetAtPath(path) as TextureImporter;

                if (importer == null)
                    continue;

                importer.isReadable = true;
                importer.SaveAndReimport();

                fixedCount++;

                Debug.Log("Enabled Read/Write: " + path);
            }
        }

        AssetDatabase.SaveAssets();

        Debug.Log("Fixed detail textures: " + fixedCount);
    }
}
