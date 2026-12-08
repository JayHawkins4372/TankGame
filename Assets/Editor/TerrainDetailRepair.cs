using UnityEngine;
using UnityEditor;

public static class TerrainDetailRepair
{
    [MenuItem("Tools/Terrain/Repair Missing Detail Textures")]
    public static void Repair()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        Texture2D texture = Selection.activeObject as Texture2D;
        if (texture == null || !EditorUtility.IsPersistent(texture))
        {
            EditorUtility.DisplayDialog("Select texture", "Select a valid foliage texture in the Project window first.", "OK");
            return;
        }
        if (!EditorUtility.DisplayDialog("Repair missing textures", "Replace all missing non-mesh detail textures with " + texture.name + "? Existing detail indices and density maps will be retained. Back up your project first.", "Repair", "Cancel")) return;
        if (!texture.isReadable)
        {
            var importer = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(texture)) as TextureImporter;
            if (importer == null) { Debug.LogError("Cannot enable Read/Write on selected texture."); return; }
            importer.isReadable = true;
            importer.SaveAndReimport();
            texture = AssetDatabase.LoadAssetAtPath<Texture2D>(importer.assetPath);
            if (texture == null || !texture.isReadable) return;
        }
        int count = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:TerrainData", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TerrainData data = AssetDatabase.LoadAssetAtPath<TerrainData>(path);
            if (data == null) continue;
            var prototypes = data.detailPrototypes;
            bool changed = false;
            for (int i = 0; i < prototypes.Length; i++)
            {
                var p = prototypes[i];
                if (p == null || p.usePrototypeMesh || p.prototypeTexture != null) continue;
                p.prototypeTexture = texture;
                prototypes[i] = p;
                changed = true;
                count++;
                Debug.Log(path + " | Detail " + i + " | Replacement: " + texture.name, data);
            }
            if (!changed) continue;
            Undo.RegisterCompleteObjectUndo(data, "Repair missing detail textures");
            data.detailPrototypes = prototypes;
            data.RefreshPrototypes();
            EditorUtility.SetDirty(data);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Detail repair complete. Replaced " + count + " missing textures.");
    }
}
