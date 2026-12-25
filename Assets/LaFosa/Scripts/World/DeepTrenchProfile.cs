using UnityEngine;

namespace LaFosa
{
    // A true 3D cavity below the existing shelf; FloorHeight describes only the upper terrain.
    public static class DeepTrenchProfile
    {
        public const float EntranceDepth = 88, BottomDepth = 1100;
        public static readonly Vector2 Axis = new Vector2(0, 76);
        public const int Sides = 32;
        // Each station stores depth, east/north offset and horizontal radius.
        static readonly Vector4[] Stations = {
            new Vector4(88,0,0,4),
            new Vector4(104,0,0,15),
            new Vector4(120,0,0,85),
            new Vector4(216,0,0,86),
            new Vector4(240,-60,0,14),
            new Vector4(272,-60,0,15),
            new Vector4(296,0,0,88),
            new Vector4(392,0,0,88),
            new Vector4(416,62,0,14),
            new Vector4(472,62,0,15),
            new Vector4(496,0,0,92),
            new Vector4(592,0,0,92),
            new Vector4(616,-66,0,14),
            new Vector4(688,-66,0,15),
            new Vector4(712,0,0,94),
            new Vector4(808,0,0,94),
            new Vector4(832,66,0,14),
            new Vector4(908,66,0,15),
            new Vector4(932,0,0,96),
            new Vector4(1024,0,0,96),
            new Vector4(1040,-68,0,13),
            new Vector4(1052,-68,0,14),
            new Vector4(1072,0,0,92),
            new Vector4(1100,0,0,92)
        };
        public static readonly float[] Bridges = {164,340,540,756,976};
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
            return new Vector2(r, r * .70f);
        }
        // Both strands lead to the same side shaft. Depth remains monotonic for air accounting.
        public static readonly float[] Floors = {0,0,240,416,616,832,1040,1100};
        public static readonly float[] Exits = { 0,-60,62,-66,66,-68,0 };
        public static float CrossingStart(int i) => i==5 ? 1072 : Bridges[i]-36;
        public static Vector3 Route(float depth, int branch = 1)
        {
            float x=0, offset=0;
            for(int i=0;i<Exits.Length-1;i++)
            {
                float t=Mathf.InverseLerp(CrossingStart(i),CrossingStart(i)+20,depth);
                if(t<=0) break;
                x=Mathf.Lerp(Exits[i],Exits[i+1],t);
                if(t<1)
                {
                    offset=branch*8*Mathf.Sin(Mathf.PI*t);
                    break;
                }
            }
            return new Vector3(x,-depth,Axis.y+offset);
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
        // Broad opposing shelves alternate above and below each stone bridge.
        public static readonly int[] ShelfOffsets = { -48, -28, 28, 48 };
        public static float ShelfAngle(int chamber, int tier)
            => chamber * .63f + tier * 1.23f + .35f;
        static float ShelfInset(float depth, float angle)
        {
            float inset = 0;
            for (int i=0;i<Bridges.Length;i++)
            {
                if (Mathf.Abs(depth-Bridges[i]) > 64) continue;
                for (int j=0;j<ShelfOffsets.Length;j++)
                {
                    float dy = depth - Bridges[i] - ShelfOffsets[j];
                    if (dy < -4 || dy > 12) continue;
                    float span = Mathf.Abs(Mathf.Cos(angle-ShelfAngle(i,j)));
                    float lip = Mathf.SmoothStep(0,1,Mathf.InverseLerp(.45f,.95f,span));
                    float rise = Mathf.InverseLerp(-4,0,dy) * (1-Mathf.InverseLerp(2,12,dy));
                    inset = Mathf.Max(inset,lip * rise * (j==1 || j==2 ? .65f : .49f));
                }
            }
            return inset;
        }
        public static Vector3 Wall(float depth, int side)
        {
            float angle = side * Mathf.PI * 2 / Sides;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Vector2 square = direction / Mathf.Max(Mathf.Abs(direction.x), Mathf.Abs(direction.y)) * 4;
            float shape = 1 + .11f * Mathf.Sin(angle * 3 + depth * .031f) + .06f * Mathf.Sin(angle * 7 - depth * .047f);
            // Side chambers and irregular ledges; the broad lower room remains connected.
            float alcove = Mathf.Pow(Mathf.Max(0, Mathf.Cos(angle - .4f)), 12) * Mathf.Exp(-Mathf.Pow((depth - 340) / 32, 2)) * 15;
            alcove += Mathf.Pow(Mathf.Max(0, -Mathf.Cos(angle)), 12) * Mathf.Exp(-Mathf.Pow((depth - 540) / 42, 2)) * 18;
            Vector2 ellipse = Vector2.Scale(direction, Width(depth)) * shape + direction * alcove;
            // Keep shaft mouths clear along the east-west axis.
            float inset = ShelfInset(depth,angle)*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.21f,.61f,Mathf.Abs(direction.y)));
            if (Mathf.Abs(direction.y)<.4f && Width(depth).x>45)
                ellipse.x = direction.x * Mathf.Max(Width(depth).x*.96f,Mathf.Abs(ellipse.x));
            if(inset>0) ellipse *= Mathf.Max(1-inset,Mathf.Min(1,15/ellipse.magnitude));
            Vector2 point = Center(depth) + Vector2.Lerp(square, ellipse, Mathf.Clamp01((depth - EntranceDepth) / 16));
            return new Vector3(point.x, -depth, point.y);
        }
        public static bool IsOpeningCell(float x, float z, float step)
            => x >= -4 && x + step <= 4 && z >= 72 && z + step <= 80;

    }
}
