using System.Diagnostics;

namespace AdventOfCode.Solutions;

public class Day06 : ISolution<Day06, int, (int, int)>
{
    public static async ValueTask<int> Part1(TextReader reader, CancellationToken cancellation)
    {
        var neighbours = await ParseGraph(reader, cancellation);

        while (neighbours.Count > 1)
        {
            IReadOnlyList<int> removed =
            [
                .. neighbours.Where(kvp => kvp.Value.Count < 4).Select(kvp => kvp.Key),
            ];

            foreach (var remove in removed)
            {
                neighbours.Remove(remove);
            }

            foreach (var left in neighbours)
            {
                left.Value.ExceptWith(removed);
            }
        }
        return neighbours.Keys.Single();
    }

    public static ValueTask<(int, int)> Part2(TextReader reader, CancellationToken cancellation) =>
        Part2((47, 30), (29, 59), (56, 35), reader, cancellation);

    public static async ValueTask<(int, int)> Part2(
        (int X, int Y) coordinates1,
        (int X, int Y) coordinates2,
        (int X, int Y) coordinates3,
        TextReader reader,
        CancellationToken cancellation
    )
    {
        var neighbours = await ParseGraph(reader, cancellation);

        return GetCoordinatesOf2026(
            neighbours,
            new Xy(coordinates1.X, coordinates1.Y),
            new Xy(coordinates2.X, coordinates2.Y),
            new Xy(coordinates3.X, coordinates3.Y)
        );
    }

    private static (int, int) GetCoordinatesOf2026(
        Dictionary<int, HashSet<int>> neighbours,
        Xy xy1,
        Xy xy2,
        Xy xy3
    )
    {
        var coordinateSystem = new WzCoordinateSystem(neighbours);

        var wz1 = coordinateSystem.Find(1);
        var wz2 = coordinateSystem.Find(2);
        var wz3 = coordinateSystem.Find(3);

        var transformation = OrthogonalAffineTransformation.FindTransformation(
            xy1,
            wz1,
            xy2,
            wz2,
            xy3,
            wz3
        );

        var wz2026 = coordinateSystem.Find(2026);
        var xy2026 = transformation.Apply(wz2026);
        return (xy2026.X, xy2026.Y);
    }

    private static int Distance(Dictionary<int, HashSet<int>> neighbours, int from, int to)
    {
        if (from == to)
        {
            return 0;
        }

        HashSet<int> seen = [from];
        var toDos = new Dictionary<int, int> { [from] = 0 };

        for (var distance = 0; toDos.Count > 0; ++distance)
        {
            var nextDistance = distance + 1;
            toDos = toDos
                .SelectMany(t =>
                    neighbours[t.Key]
                        .Select(n => KeyValuePair.Create(n, nextDistance))
                        .Where(kvp => seen.Add(kvp.Key))
                )
                .ToDictionary();

            if (toDos.ContainsKey(to))
            {
                return nextDistance;
            }
        }

        throw new ArgumentException($"Cannot find path from {from} to {to}");
    }

    private static async ValueTask<Dictionary<int, HashSet<int>>> ParseGraph(
        TextReader reader,
        CancellationToken cancellation
    )
    {
        var neighbours = new Dictionary<int, HashSet<int>>();
        await foreach (var line in reader.ReadLinesAsync().WithCancellation(cancellation))
        {
            var dash = line.IndexOf('-');
            var from = int.Parse(line.AsSpan(..dash));
            var toPart = line.AsSpan(dash + 1);

            foreach (var range in toPart.Split(','))
            {
                var to = int.Parse(toPart[range]);
                AddNeighbours(from, to);
            }
        }
        return neighbours;

        void AddNeighbours(int from, int to)
        {
            if (neighbours.TryGetValue(from, out var neighboursOfFrom) is false)
            {
                neighbours[from] = neighboursOfFrom = [];
            }
            neighboursOfFrom.Add(to);

            if (neighbours.TryGetValue(to, out var neighboursOfTo) is false)
            {
                neighbours[to] = neighboursOfTo = [];
            }
            neighboursOfTo.Add(from);
        }
    }

    private class WzCoordinateSystem
    {
        private readonly Dictionary<int, HashSet<int>> _neighbours;
        private readonly int _firstCorner;
        private readonly int _secondCorner;
        private readonly int _width;

        public WzCoordinateSystem(Dictionary<int, HashSet<int>> neighbours)
        {
            _neighbours = neighbours;
            var corners = neighbours
                .Where(kvp => kvp.Value.Count is 2)
                .Select(kvp => kvp.Key)
                .ToArray();
            _firstCorner = corners[0];
            _secondCorner = corners.Skip(1).MinBy(c => Distance(neighbours, _firstCorner, c));
            _width = Distance(neighbours, _firstCorner, _secondCorner);
        }

        public Wz Find(int id)
        {
            var d1 = Distance(_neighbours, _firstCorner, id);
            var d2 = Distance(_neighbours, _secondCorner, id);

            var w = (d1 - d2 + _width) / 2;
            var z = (d1 + d2 - _width) / 2;
            return new Wz(w, z);
        }
    }

    private readonly record struct Xy(int X, int Y);

    private readonly record struct Wz(int W, int Z);

    private readonly record struct OrthogonalAffineTransformation(
        int U,
        int V,
        int Cos,
        int Sin,
        int S
    )
    {
        public Xy Apply(Wz point)
        {
            var x = S * (Cos * point.W - Sin * point.Z) + U;
            var y = Sin * point.W + Cos * point.Z + V;

            return new Xy(x, y);
        }

        public static OrthogonalAffineTransformation FindTransformation(
            Xy xy1,
            Wz wz1,
            Xy xy2,
            Wz wz2,
            Xy xy3,
            Wz wz3
        )
        {
            /*
             * The grid can only be rotated to land on itself
             * We u, v, θ, s such that:
             *   s is in { -1, 1}
             *   θ is in { 0, π/2, π, 3π/2 }
             *   x = s (cos(θ) * w - sin(θ) * z) + u
             *   y = sin(θ) * w + cos(θ) * z + v
             *
             * Solving for u, v, this gives
             *
             *  u = x - s cos(θ) w + sin(θ) z
             *  v = y - s sin(θ) w - cos(θ) z
             *
             */

            foreach (
                var transformation in Enumerable
                    .Range(0, 4)
                    .Select(i => double.Pi / 2d * i)
                    .SelectMany<double, OrthogonalAffineTransformation>(theta =>
                        [
                            GetOrthogonalTransformation(xy1, wz1, theta, 1),
                            GetOrthogonalTransformation(xy1, wz1, theta, -1),
                        ]
                    )
            )
            {
                if (transformation.Apply(wz2) == xy2 && transformation.Apply(wz3) == xy3)
                {
                    return transformation;
                }
            }

            throw new ArgumentException("Could not find valid orthogonal affine transformation.");
        }

        private static OrthogonalAffineTransformation GetOrthogonalTransformation(
            Xy xy,
            Wz wz,
            double theta,
            int s
        )
        {
            var cos = (int)double.Round(double.Cos(theta));
            var sin = (int)double.Round(double.Sin(theta));
            Debug.Assert(1 == cos * cos + sin * sin);

            var u = xy.X - s * cos * wz.W + s * sin * wz.Z;
            var v = xy.Y - sin * wz.W - cos * wz.Z;
            var transformation = new OrthogonalAffineTransformation(u, v, cos, sin, s);

            Debug.Assert(transformation.Apply(wz) == xy);

            return transformation;
        }
    }
}
