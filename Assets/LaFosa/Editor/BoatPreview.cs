using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace LaFosa.Editor
{
    public static class BoatPreview
    {
        public static void BuildAndExport() { ProjectSetup.BuildWindows(); Export(); }
        [MenuItem("La Fosa/Exportar preparación de lancha (sin jugar)")]
        public static void Export()
        {
            var config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/LaFosa/Data/Expedicion.asset");
            var preview = new PreviewRenderUtility();
            var root = new GameObject("Lancha estática sin jugar");
            var session = root.AddComponent<GameSession>(); session.Initialize(config);
            try
            {
                var builder = new WorldBuilder(root.transform, config);
                var boat = (SurfaceVehicle)typeof(WorldBuilder).GetMethod("BuildVehicle", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(builder, new object[] { session, GearKind.Boat, Vector3.zero });
                boat.Deliver(); preview.AddSingleGO(root);
                preview.camera.orthographic = true; preview.camera.orthographicSize = 3.6f;
                preview.camera.nearClipPlane = .1f; preview.camera.farClipPlane = 80;
                preview.camera.clearFlags = CameraClearFlags.SolidColor; preview.camera.backgroundColor = new Color(.12f, .25f, .29f);
                preview.camera.transform.position = new Vector3(5, 5, -7); preview.camera.transform.LookAt(Vector3.up * .5f);
                preview.ambientColor = new Color(.7f, .74f, .75f);
                preview.lights[0].intensity = 1.2f; preview.lights[0].transform.rotation = Quaternion.Euler(45, -30, 0);
                preview.lights[1].intensity = .6f; preview.lights[1].transform.rotation = Quaternion.Euler(25, 150, 0);
                foreach (var text in root.GetComponentsInChildren<TextMesh>()) text.transform.rotation = preview.camera.transform.rotation;
                preview.BeginStaticPreview(new Rect(0, 0, 1200, 900)); preview.Render();
                var image = preview.EndStaticPreview();
                Directory.CreateDirectory("Docs/Lancha"); File.WriteAllBytes("Docs/Lancha/preparacion.png", image.EncodeToPNG()); Object.DestroyImmediate(image);
                Debug.Log("LA_FOSA_BOAT_PREVIEW_OK · Puesto de preparación, sin Play Mode ni partida.");
            }
            finally
            {
                var materials = root.GetComponentsInChildren<Renderer>(true).Select(r => r.sharedMaterial).Where(m => m != null && !AssetDatabase.Contains(m)).Distinct().ToArray();
                var meshes = root.GetComponentsInChildren<MeshFilter>(true).Select(m => m.sharedMesh).Where(m => m != null && m.name == "Octaedro low poly").Distinct().ToArray();
                preview.Cleanup(); if (root != null) Object.DestroyImmediate(root);
                foreach (var material in materials) Object.DestroyImmediate(material);
                foreach (var mesh in meshes) Object.DestroyImmediate(mesh);
                Time.timeScale = 1;
            }
        }
    }
}
