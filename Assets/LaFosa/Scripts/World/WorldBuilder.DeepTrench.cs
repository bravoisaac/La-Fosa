using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace LaFosa
{
    public sealed partial class WorldBuilder
    {
        public static Mesh CreateDeepTrenchMesh(bool section = false)
        {
            var vertices = new List<Vector3>(); var colors = new List<Color>(); var triangles = new List<int>();
            void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 normal, bool wall, bool clipped = false)
            {
                if (section && wall && !clipped)
                {
                    var input = new[] { a, b, c }; var polygon = new List<Vector3>();
                    for (int i = 0; i < 3; i++)
                    {
                        var from = input[i]; var to = input[(i + 1) % 3];
                        bool inside = from.z >= DeepTrenchProfile.Axis.y, nextInside = to.z >= DeepTrenchProfile.Axis.y;
                        if (inside) polygon.Add(from);
                        if (inside != nextInside) polygon.Add(Vector3.Lerp(from, to, (DeepTrenchProfile.Axis.y - from.z) / (to.z - from.z)));
                    }
                    for (int i = 1; i + 1 < polygon.Count; i++) Face(polygon[0], polygon[i], polygon[i + 1], normal, true, true);
                    return;
                }
                if (Vector3.Dot(Vector3.Cross(b - a, c - a), normal) < 0) { var swap = b; b = c; c = swap; }
                float depth = -(a.y + b.y + c.y) / 3;
                Color color = depth < 260 ? new Color(.16f,.52f,.46f) :
                    depth < 460 ? new Color(.48f,.53f,.49f) :
                    depth < 680 ? new Color(.32f,.23f,.56f) :
                    depth < 900 ? new Color(.18f,.39f,.43f) :
                    depth < 1010 ? new Color(.42f,.19f,.12f) : new Color(.08f,.42f,.45f);
                float shimmer = Mathf.Sin(a.x*.24f + Mathf.Sin(a.z*.31f) + depth*.16f);
                color *= 1.18f + .25f * shimmer;
                if (!wall) color *= .84f;
                if (section && !wall && depth < 1000) color = new Color(.065f, .12f, .15f);
                color *= .9f + .1f * Mathf.Sin(a.x * .7f + a.y * .13f);
                int index = vertices.Count;
                vertices.Add(a); vertices.Add(b); vertices.Add(c);
                colors.Add(color); colors.Add(color); colors.Add(color);
                triangles.Add(index); triangles.Add(index + 1); triangles.Add(index + 2);
            }
            for (float depth = DeepTrenchProfile.EntranceDepth; depth < DeepTrenchProfile.BottomDepth; depth += 4)
            {
                float nextDepth = Mathf.Min(depth + 4, DeepTrenchProfile.BottomDepth);
                for (int side = 0; side < DeepTrenchProfile.Sides; side++)
                {
                    var a = DeepTrenchProfile.Wall(depth, side); var b = DeepTrenchProfile.Wall(depth, side + 1);
                    var c = DeepTrenchProfile.Wall(nextDepth, side); var d = DeepTrenchProfile.Wall(nextDepth, side + 1);
                    var center = DeepTrenchProfile.Center((depth + nextDepth) * .5f);
                    var inward = new Vector3(center.x - (a.x + b.x) * .5f, 0, center.y - (a.z + b.z) * .5f);
                    Face(a, c, b, inward, true); Face(b, c, d, inward, true);
                }
            }
            Vector2 bottom = DeepTrenchProfile.Center(DeepTrenchProfile.BottomDepth);
            for (int side = 0; side < DeepTrenchProfile.Sides; side++)
                Face(new Vector3(bottom.x, -DeepTrenchProfile.BottomDepth, bottom.y), DeepTrenchProfile.Wall(DeepTrenchProfile.BottomDepth, side),
                    DeepTrenchProfile.Wall(DeepTrenchProfile.BottomDepth, side + 1), Vector3.up, false);
            // Transverse stone vaults join both walls, leaving two separate shafts.
            foreach (float depth in DeepTrenchProfile.Bridges)
            {
                Vector2 center = DeepTrenchProfile.Center(depth);
                Vector3 Spine(float z) => new Vector3(center.x + 1.4f * Mathf.Sin(z * .18f),
                    -depth - .003f * z * z, center.y + z);
                Vector3 Rim(float z, int side)
                {
                    float angle = side * Mathf.PI / 8;
                    float r = (depth < 260 ? 6 : 9) + .55f * Mathf.Sin(side * 3 + z);
                    return Spine(z) + new Vector3(r * Mathf.Cos(angle), 7 * Mathf.Sin(angle), 0);
                }
                for (int z = -96; z < 96; z += 4)
                    for (int i = 0; i < 16; i++)
                    {
                        var a = Rim(z,i); var b = Rim(z,i+1);
                        var c = Rim(z+4,i); var d = Rim(z+4,i+1);
                        var normal = (a+b)*.5f - Spine(z);
                        Face(a,b,c,normal,false); Face(c,b,d,normal,false);
                    }
            }
            var mesh = new Mesh { name = section ? "Fosa profunda · sección de editor" : "Fosa profunda · cavidad y ramales", indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(vertices); mesh.SetTriangles(triangles, 0); mesh.SetColors(colors); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            return mesh;
        }
        public void BuildDeepTrench()
        {
            var mesh = CreateDeepTrenchMesh();
            var cavity = new GameObject("Fosa profunda · 88 a 1100 m"); cavity.transform.SetParent(root, false);
            cavity.AddComponent<MeshFilter>().sharedMesh = mesh;
            cavity.AddComponent<MeshRenderer>().sharedMaterial = new Material(Shader.Find("LaFosa/Faceted"));
            cavity.AddComponent<MeshCollider>().sharedMesh = mesh;
            MarineLife.Populate(cavity.transform);
            BuildTrenchSites();
            var mint = Mat("Ruta de descenso", new Color(.17f,1,.81f), true);
            var amber = Mat("Paso alternativo", new Color(1,.59f,.14f), true);
            for (int depth = 84; depth <= 1098; depth++)
            {
                var main = DeepTrenchProfile.Route(depth);
                var other = DeepTrenchProfile.Route(depth,-1);
                if (depth%4!=0 && Vector3.Distance(main,DeepTrenchProfile.Route(depth-1)) < 2) continue;
                Shape("Baliza de descenso", PrimitiveType.Sphere, main, Vector3.one * .34f, mint, false);
                if (Vector3.Distance(main,other) > 1)
                    Shape("Baliza del ramal", PrimitiveType.Sphere, other, Vector3.one * .34f, amber, false);
            }
            for(int i=0;i<6;i++)
            {
                float start=DeepTrenchProfile.CrossingStart(i);
                var entry=DeepTrenchProfile.Route(start);
                var exit=DeepTrenchProfile.Route(start+20);
                string heading=exit.x<entry.x?"OESTE":"ESTE";
                Label((i==5?"CORAZÓN":"SIGUIENTE POZO")+"   /   "+heading+"\n"+Mathf.Abs(exit.x-entry.x)+" m",entry+Vector3.forward*3,.16f,Color.white);
                if(i<5)
                {
                    // Four crystal tips frame the opening without blocking the passage.
                    var mouth=DeepTrenchProfile.Route(DeepTrenchProfile.Floors[i+2]);
                    for(int j=0;j<4;j++)
                    {
                        Vector3 side=Quaternion.Euler(0,90*j,0)*Vector3.forward;
                        Rock("Borde del pozo",mouth+side*7,new Vector3(.42f,1.8f,.42f),mint,false);
                    }
                }
                if(i<5) Label("BAJADA   /   "+(i+1)+" DE 5",exit+Vector3.forward*3,.16f,Color.white);
            }
            Label("META   /   CORAZÓN DE LA FOSA   1100 m\nSigue las luces turquesa o ámbar", DeepTrenchProfile.Route(89) + Vector3.right * 2, .12f, Color.white);
            string[] names = {"PASO DE LOS JARDINES", "CATEDRAL DE LAS MAREAS", "BOSQUE DE LUZ", "ARCHIVO HUNDIDO", "FRACTURA TERMAL"};
            var stone = Mat("Piedra tallada", new Color(.34f,.45f,.48f));
            var lilac = Mat("Esporas", new Color(.77f,.34f,1),true);
            var lava = Mat("Fisura", new Color(1,.25f,.035f),true);
            for (int i = 0; i < names.Length; i++)
            {
                float depth = DeepTrenchProfile.Bridges[i];
                var c = DeepTrenchProfile.Center(depth);
                var top = new Vector3(c.x, 7-depth, c.y);
                Label(names[i] + "\nCRUZA HASTA EL POZO LATERAL", top + Vector3.up * 7, .29f, Color.white);
                for (int j = -3; j <= 3; j++)
                {
                    var p = top + new Vector3(j%2 == 0 ? -3 : 3, -2, j * 3);
                    float h = 3 + (j+3)%3 * 1.5f;
                    if (i == 1 || i == 3)
                    {
                        Shape("Columna", PrimitiveType.Cylinder, p + Vector3.up*h*.5f, new Vector3(1,h*.5f,1), stone);
                        Shape("Capitel", PrimitiveType.Cube, p + Vector3.up*h, new Vector3(1.6f,.4f,1.6f), i==1 ? amber : mint);
                    }
                    else if (i == 2 || i == 0)
                    {
                        Shape("Tallo", PrimitiveType.Cylinder, p + Vector3.up*h*.5f, new Vector3(.35f,h*.5f,.35f), stone);
                        Shape("Hongo luminiscente", PrimitiveType.Sphere, p + Vector3.up*h, new Vector3(3,.9f,3), i == 0 ? mint : lilac);
                    }
                    else
                    {
                        Shape("Chimenea mineral", PrimitiveType.Cylinder, p + Vector3.up*h*.35f, new Vector3(1.2f,h*.35f,1.2f), stone);
                        Shape("Respiradero", PrimitiveType.Sphere, p + Vector3.up*h*.7f, new Vector3(1,.4f,1), lava);
                    }
                }
            }
            var heart = new Vector3(0,-1094,82);
            for (int i=0; i<24; i++)
            {
                float a = i * Mathf.PI / 12;
                Shape("Anillo del corazón", PrimitiveType.Cube, heart + new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*5,
                    new Vector3(.7f,1.36f,.75f), i%3==0 ? mint : stone).transform.Rotate(0,0,15*i);
            }
            Shape("Núcleo", PrimitiveType.Sphere, heart, Vector3.one*2, mint, false);
            Label("CORAZÓN DE LA FOSA\nFONDO   /   1100 m", heart + Vector3.up*2.6f, .26f, Color.white);
            foreach (var band in config.pressureBands)
            {
                var point = DeepTrenchProfile.Route(band.depth) + Vector3.right * 2;
                Label("NIVEL " + config.PressureLevel(band.depth) + " · " + band.depth + " m\nPRESIÓN ↑ · AIRE ×" + band.airMultiplier.ToString("0.##") + "\nRESERVA AIRE PARA ASCENDER",
                    point, .18f, new Color(.65f, 1, .9f));
            }
        }
    }
}
