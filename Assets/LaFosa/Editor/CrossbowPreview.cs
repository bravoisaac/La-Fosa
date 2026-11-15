using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace LaFosa.Editor
{
    public static class CrossbowPreview
    {
        public static void BuildAndExport() { ProjectSetup.BuildWindows(); Export(); }
        [MenuItem("La Fosa/Exportar ballesta (sin jugar)")]
        public static void Export()
        {
            var preview = new PreviewRenderUtility();
            var root = new GameObject("Ballesta estática sin jugar"); preview.AddSingleGO(root);
            var models = new WorldBuilder(root.transform, null).BuildFishingTools(root.transform);
            for (int i = 0; i < models.Length; i++) models[i].SetActive(i == 4);
            var materials = root.GetComponentsInChildren<Renderer>(true).SelectMany(r => r.sharedMaterials).Where(m => m != null && !AssetDatabase.Contains(m)).Distinct().ToArray();
            var meshes = root.GetComponentsInChildren<MeshFilter>(true).Select(m => m.sharedMesh).Where(m => m != null && m.name == "Octaedro low poly").Distinct().ToArray();
            try
            {
                preview.camera.fieldOfView = 76; preview.camera.nearClipPlane = .06f; preview.camera.farClipPlane = 10;
                preview.camera.clearFlags = CameraClearFlags.SolidColor; preview.camera.backgroundColor = new Color(.055f, .16f, .19f);
                preview.camera.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                preview.ambientColor = new Color(.65f, .7f, .73f);
                preview.lights[0].intensity = 1.3f; preview.lights[0].transform.rotation = Quaternion.Euler(35, -30, 0);
                preview.lights[1].intensity = .6f; preview.lights[1].transform.rotation = Quaternion.Euler(15, 150, 0);
                Directory.CreateDirectory("Docs/Equipo");
                foreach (bool aim in new[] { false, true })
                {
                    preview.camera.fieldOfView = aim ? 38 : 76;
                    if (aim) models[4].transform.localPosition = new Vector3(0, -.16f, .65f);
                    preview.BeginStaticPreview(new Rect(0, 0, 1600, 900)); preview.Render(); var image = preview.EndStaticPreview();
                    File.WriteAllBytes("Docs/Equipo/ballesta" + (aim ? "-mira" : "") + ".png", image.EncodeToPNG()); Object.DestroyImmediate(image);
                }
                Debug.Log("LA_FOSA_CROSSBOW_PREVIEW_OK · Modelo y mira estáticos, sin Play Mode.");
            }
            finally
            {
                preview.Cleanup();
                foreach (var material in materials) Object.DestroyImmediate(material);
                foreach (var mesh in meshes) Object.DestroyImmediate(mesh);
            }
        }
    }
}
