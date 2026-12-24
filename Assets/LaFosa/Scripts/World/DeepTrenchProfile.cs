using UnityEngine;

namespace LaFosa
{
    // A true 3D cavity below the existing shelf; FloorHeight describes only the upper terrain.
    public static class DeepTrenchProfile
    {
        public const float EntranceDepth = 88, BottomDepth = 650;
        public static readonly Vector2 Axis = new Vector2(0, 76);
        public const int Sides = 32;
        // Each station stores depth, east/north offset and horizontal radius.
        static readonly Vector4[] Stations = {
            new Vector4(88,0,0,4), new Vector4(112,0,0,29),
            new Vector4(132,0,0,40), new Vector4(152,0,0,35),
            new Vector4(172,23,8,16), new Vector4(196,23,8,19),
            new Vector4(216,12,12,51), new Vector4(240,12,12,54),
            new Vector4(260,12,12,48), new Vector4(284,-22,-4,19),
            new Vector4(308,-22,-4,21), new Vector4(332,-14,-12,56),
            new Vector4(356,-14,-12,62), new Vector4(380,-14,-12,53),
            new Vector4(408,24,-6,18), new Vector4(432,24,-6,21),
            new Vector4(456,12,14,56), new Vector4(480,12,14,61),
            new Vector4(504,12,14,54), new Vector4(532,-25,8,19),
            new Vector4(556,-25,8,24), new Vector4(580,-10,-9,62),
            new Vector4(600,-10,-9,66), new Vector4(620,0,0,72),
            new Vector4(650,0,0,83)
        };
        public static readonly float[] Bridges = {132,240,356,480,600};
        static Vector4 Station(float depth)
        {
            for (int i = 1; i < Stations.Length; i++)
            {
                var a = Stations[i-1]; var b = Stations[i];
                if (depth <= b.x) return Vector4.Lerp(a,b,Mathf.InverseLerp(a.x,b.x,depth));
            }
            return Stations[Stations.Length-1];
        }
        public static Vector2 Center(float depth)
        {
            var s = Station(depth);
            return Axis + new Vector2(s.y,s.z);
        }
        public static Vector2 Width(float depth)
        {
            float r = Station(depth).w;
            return new Vector2(r, r * .82f);
        }
        public static Vector3 Route(float depth, int branch = 1)
        {
            var c = Center(depth);
            for (int i = 0; i < Bridges.Length; i++)
            {
                float delta = Mathf.Abs(depth - Bridges[i]);
                if (delta >= 20) continue;
                float turn = 1 - Mathf.SmoothStep(0,1,Mathf.InverseLerp(6,20,delta));
                c.x += branch * (i % 2 == 0 ? 1 : -1) * turn * (i == 0 ? 12 : 16);
            }
            return new Vector3(c.x,-depth,c.y);
        }
        static readonly float[] Distances = BuildDistances();
        static float[] BuildDistances()
        {
            var distances = new float[(int)BottomDepth + 1];
            for (int i = 1; i < distances.Length; i++)
                distances[i] = distances[i-1] + Vector3.Distance(Route(i-1),Route(i));
            return distances;
        }
        public static float RouteLength(float depth)
        {
            int i = Mathf.Clamp(Mathf.FloorToInt(depth),0,Distances.Length-2);
            return Mathf.Lerp(Distances[i],Distances[i+1],depth-i) + Mathf.Max(0,depth-BottomDepth);
        }
        public static Vector3 Wall(float depth, int side)
        {
            float angle = side * Mathf.PI * 2 / Sides;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Vector2 square = direction / Mathf.Max(Mathf.Abs(direction.x), Mathf.Abs(direction.y)) * 4;
            float shape = 1 + .11f * Mathf.Sin(angle * 3 + depth * .031f) + .06f * Mathf.Sin(angle * 7 - depth * .047f);
            // Side chambers and irregular ledges; the broad lower room remains connected.
            float alcove = Mathf.Pow(Mathf.Max(0, Mathf.Cos(angle - .4f)), 12) * Mathf.Exp(-Mathf.Pow((depth - 235) / 32, 2)) * 15;
            alcove += Mathf.Pow(Mathf.Max(0, -Mathf.Cos(angle)), 12) * Mathf.Exp(-Mathf.Pow((depth - 375) / 42, 2)) * 18;
            Vector2 ellipse = Vector2.Scale(direction, Width(depth)) * shape + direction * alcove;
            Vector2 point = Center(depth) + Vector2.Lerp(square, ellipse, Mathf.Clamp01((depth - EntranceDepth) / 16));
            return new Vector3(point.x, -depth, point.y);
        }
        public static bool IsOpeningCell(float x, float z, float step)
            => x >= -4 && x + step <= 4 && z >= 72 && z + step <= 80;

    }
}
