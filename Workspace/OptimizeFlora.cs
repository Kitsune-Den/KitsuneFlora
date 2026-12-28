// Editor script ~ drop at Assets/Editor/OptimizeFlora.cs
//
// Menu: Tools > Kitsune > Optimize Flora (LODs, Textures, Materials)
// Batch: Unity -batchmode -quit -projectPath <project>
//        -executeMethod OptimizeFlora.ApplyAndBuild -floraOut <file.unity3d> -logFile <log>
//
// Run it after WrapTreePrefabs, and again after every re-wrap: wrapping starts
// from the source prefabs and drops the LOD changes made here. Every step is
// safe to repeat. It edits the wrappers in place, so the bundle asset's
// Objects list stays valid.
//
// ApplyAndBuild writes the bundle WITHOUT BuildAssetBundleOptions.CompleteAssets.
// The exporter's own Export button uses CompleteAssets, which packs every
// texture and mesh of each source prefab, used or not (100 MB of roadside
// billboards in 0.6.0). Tag the result with tag_bundle_colliders.py as usual.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class OptimizeFlora
{
    private const string WrapperDir = "Assets/KitsuneTreeWrappers";
    private const string FlowerDir = "Assets/KitsuneFlowers";
    private const string BundleAsset = "Assets/Bundles/KitsuneFloraBundle.asset";
    private const int MaxTexture = 2048;

    // Seedlings are the full tree at 0.35 scale. Drop the meshes made for a
    // full-size tree seen from up close: value = the first LOD that stays.
    private static readonly Dictionary<string, int> SeedlingFirstLod = new Dictionary<string, int>
    {
        { "treeKitsuneSakuraSmallRoot", 2 },
        { "treeKitsuneSakuraLeafSmallRoot", 2 },
        { "treeKitsunePlaneTreeSmallRoot", 1 },
        { "treeKitsuneKeyakiSmallRoot", 1 },
    };

    private static readonly string[] GrownFlowers =
        { "SpiderLily", "Hydrangea", "Camellia", "Iris", "Azalea" };

    // Share of the screen height at which the next LOD takes over, and at which
    // the plant stops being drawn. A 1 m flower fills 0.01 at about 80 m.
    private static readonly float[] FlowerLodHeights = { 0.15f, 0.05f, 0.01f };

    [MenuItem("Tools/Kitsune/Optimize Flora (LODs, Textures, Materials)")]
    public static void Apply()
    {
        FixFlowerImports();
        foreach (var kv in SeedlingFirstLod) TrimSeedling(kv.Key, kv.Value);
        foreach (var flower in GrownFlowers) AddFlowerLods(flower);

        var wrappers = AssetDatabase.FindAssets("t:Prefab", new[] { WrapperDir })
            .Select(AssetDatabase.GUIDToAssetPath).ToArray();
        FixMaterialsAndTextures(wrappers);
        AssetDatabase.SaveAssets();
        Debug.Log("[KitsuneFlora] Optimize done.");
    }

    // The LOD meshes must come in with the same scale, axes and normals as the
    // full mesh. Their material comes from the full mesh's renderer.
    private static void FixFlowerImports()
    {
        foreach (var flower in GrownFlowers)
        {
            var full = AssetImporter.GetAtPath($"{FlowerDir}/treeKitsune{flower}.fbx") as ModelImporter;
            for (int level = 1; level <= 2; level++)
            {
                var path = $"{FlowerDir}/treeKitsune{flower}_LOD{level}.fbx";
                var lod = AssetImporter.GetAtPath(path) as ModelImporter;
                if (full == null || lod == null)
                    throw new FileNotFoundException("Copy Workspace/FlowerMeshes/*.fbx in first", path);
                lod.globalScale = full.globalScale;
                lod.useFileScale = full.useFileScale;
                lod.bakeAxisConversion = full.bakeAxisConversion;
                lod.importNormals = full.importNormals;
                lod.normalCalculationMode = full.normalCalculationMode;
                lod.normalSmoothingAngle = full.normalSmoothingAngle;
                lod.importTangents = full.importTangents;
                lod.meshCompression = full.meshCompression;
                lod.isReadable = full.isReadable;
                lod.materialImportMode = ModelImporterMaterialImportMode.None;
                if (EditorUtility.IsDirty(lod)) lod.SaveAndReimport();
            }
        }
    }

    private static void EditWrapper(string name, Func<GameObject, bool> edit)
    {
        var path = $"{WrapperDir}/{name}.prefab";
        var root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            if (edit(root)) PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void TrimSeedling(string name, int firstLod)
    {
        EditWrapper(name, root =>
        {
            var group = root.GetComponentInChildren<LODGroup>(true);
            // Children keep their pack names (LOD0, LOD1, ...), which tells us
            // whether an earlier run already trimmed this one.
            var doomed = group.GetComponentsInChildren<Transform>(true)
                .Where(t => t.name.StartsWith("LOD") && int.Parse(t.name.Substring(3)) < firstLod)
                .ToArray();
            if (doomed.Length == 0) return false;
            group.SetLODs(group.GetLODs().Skip(firstLod).ToArray());
            foreach (var t in doomed) UnityEngine.Object.DestroyImmediate(t.gameObject);
            group.RecalculateBounds();
            Debug.Log($"[KitsuneFlora] {name}: dropped LODs below {firstLod}");
            return true;
        });
    }

    private static void AddFlowerLods(string flower)
    {
        EditWrapper($"treeKitsune{flower}Root", root =>
        {
            var full = root.transform.Find($"treeKitsune{flower}").GetComponent<MeshRenderer>();
            var renderers = new List<Renderer> { full };
            for (int level = 1; level <= 2; level++)
            {
                var old = full.transform.Find($"LOD{level}");
                if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
                var mesh = AssetDatabase.LoadAssetAtPath<GameObject>(
                    $"{FlowerDir}/treeKitsune{flower}_LOD{level}.fbx").GetComponentInChildren<MeshFilter>().sharedMesh;
                var child = new GameObject($"LOD{level}") { layer = full.gameObject.layer, tag = full.tag };
                child.transform.SetParent(full.transform, false);
                child.AddComponent<MeshFilter>().sharedMesh = mesh;
                var r = child.AddComponent<MeshRenderer>();
                EditorUtility.CopySerialized(full, r);
                renderers.Add(r);
            }
            var group = full.GetComponent<LODGroup>();
            if (group == null) group = full.gameObject.AddComponent<LODGroup>();
            group.SetLODs(renderers.Select((r, i) => new LOD(FlowerLodHeights[i], new[] { r })).ToArray());
            group.RecalculateBounds();
            Debug.Log($"[KitsuneFlora] {flower}: 3 LODs");
            return true;
        });
    }

    private static void FixMaterialsAndTextures(string[] wrappers)
    {
        var cutoffs = new Dictionary<string, float>();
        var used = new HashSet<string>();
        foreach (var path in AssetDatabase.GetDependencies(wrappers, true).Where(p => p.EndsWith(".mat")))
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            // Measured: instancing makes every Flora scene slower, not faster.
            // Mixed plants at mixed LODs give Unity too few equal meshes to batch.
            if (mat.enableInstancing)
            {
                mat.enableInstancing = false;
                EditorUtility.SetDirty(mat);
                Debug.Log($"[KitsuneFlora] instancing off: {path}");
            }
            foreach (var prop in mat.GetTexturePropertyNames())
            {
                var tex = AssetDatabase.GetAssetPath(mat.GetTexture(prop));
                if (string.IsNullOrEmpty(tex)) continue;
                used.Add(tex);
                if (prop != "_MainTex" || !mat.HasProperty("_Cutoff")) continue;
                // The shader clips (texture alpha * _Color alpha) at _Cutoff, so a
                // material with alpha 0.7 really cuts the texture at 0.71, not 0.5.
                float alpha = mat.HasProperty("_Color") ? mat.GetColor("_Color").a : 1f;
                float cutoff = Mathf.Min(mat.GetFloat("_Cutoff") / Mathf.Max(alpha, 0.01f), 0.95f);
                cutoffs[tex] = cutoffs.TryGetValue(tex, out var other) ? Mathf.Max(other, cutoff) : cutoff;
            }
        }
        foreach (var path in used) FixTexture(path, cutoffs.TryGetValue(path, out var c) ? c : 0f);
    }

    private static void FixTexture(string path, float cutoff)
    {
        // The flower palette is a 128 px colour strip: mipmaps would bleed the
        // bands into each other.
        if (path.StartsWith(FlowerDir)) return;
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null) return;
        var before = Describe(imp);
        imp.mipmapEnabled = true;
        // Without this, thin leaves fade away in the smaller mips. Materials that
        // cut at plain 0.5 (RoadsideTrees) already shipped with good mips.
        if (cutoff > 0.55f && imp.DoesSourceTextureHaveAlpha())
        {
            imp.mipMapsPreserveCoverage = true;
            imp.alphaTestReferenceValue = cutoff;
        }
        if (imp.textureCompression == TextureImporterCompression.Uncompressed)
            imp.textureCompression = TextureImporterCompression.CompressedHQ;
        if (imp.maxTextureSize > MaxTexture) imp.maxTextureSize = MaxTexture;
        var after = Describe(imp);
        if (after == before) return;
        imp.SaveAndReimport();
        Debug.Log($"[KitsuneFlora] {path}: {before} -> {after}");
    }

    private static string Describe(TextureImporter i) =>
        $"mips={i.mipmapEnabled} {i.textureCompression} max={i.maxTextureSize} cutoff={(i.mipMapsPreserveCoverage ? i.alphaTestReferenceValue : 0f):F2}";

    public static void ApplyAndBuild()
    {
        Apply();
        var args = Environment.GetCommandLineArgs();
        int at = Array.IndexOf(args, "-floraOut");
        if (at < 0) throw new ArgumentException("-floraOut <file.unity3d> is missing");
        Build(args[at + 1]);
    }

    // Same shader stripping and graphics APIs as the exporter's button, by
    // calling its own private method with our build options.
    private static void Build(string outPath)
    {
        var config = AssetDatabase.LoadMainAssetAtPath(BundleAsset);
        var objects = new List<UnityEngine.Object>();
        var list = new SerializedObject(config).FindProperty("Objects");
        for (int i = 0; i < list.arraySize; i++)
        {
            var obj = list.GetArrayElementAtIndex(i).objectReferenceValue;
            if (obj == null) throw new Exception($"Bundle asset entry {i} is missing");
            objects.Add(obj);
        }
        var editor = Editor.CreateEditor(config);
        var export = editor.GetType().GetMethod("ExportAssetBundle",
            BindingFlags.Instance | BindingFlags.NonPublic);
        Directory.CreateDirectory(Path.GetDirectoryName(outPath));
#pragma warning disable CS0618 // the exporter uses the same old API
        var options = BuildAssetBundleOptions.CollectDependencies
            | BuildAssetBundleOptions.DeterministicAssetBundle
            | BuildAssetBundleOptions.ChunkBasedCompression;
#pragma warning restore CS0618
        export.Invoke(editor, new object[] { objects.ToArray(), outPath, options,
            BuildTarget.StandaloneWindows64, config,
            new HashSet<UnityEngine.Rendering.GraphicsDeviceType>(), "" });
        if (!File.Exists(outPath)) throw new Exception("No bundle was written");
        Debug.Log($"[KitsuneFlora] Built {objects.Count} objects, {new FileInfo(outPath).Length} bytes: {outPath}");
    }
}
