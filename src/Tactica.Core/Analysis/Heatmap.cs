using System;
using System.Collections.Generic;
using Tactica.Core.Models;

namespace Tactica.Core.Analysis
{
    public enum HeatmapKind
    {
        Deaths,     // where troops were killed or knocked out
        Presence    // where formations spent their time, weighted by size
    }

    /// <summary>
    /// Splits the battlefield into a grid and counts what happened in each cell.
    /// Values are 0..1, scaled by the busiest cell of either side.
    /// </summary>
    public class Heatmap
    {
        public int Columns { get; }
        public int Rows { get; }

        // row 0 is the top of the map (highest Y)
        public float[,] Player { get; }
        public float[,] Enemy { get; }

        public float MinX { get; private set; }
        public float MinY { get; private set; }
        public float CellSize { get; private set; }

        private Heatmap(int columns, int rows)
        {
            Columns = columns;
            Rows = rows;
            Player = new float[rows, columns];
            Enemy = new float[rows, columns];
        }

        public static Heatmap Build(BattleRecord record, HeatmapKind kind, int columns = 24, int rows = 14)
        {
            var points = new List<(float x, float y, float weight, bool player)>();

            if (kind == HeatmapKind.Deaths)
            {
                foreach (var c in record.Casualties)
                {
                    if (c.State != CasualtyState.Routed)
                        points.Add((c.X, c.Y, 1, c.Side == record.PlayerSide));
                }
            }
            else
            {
                foreach (var s in record.Snapshots)
                    points.Add((s.X, s.Y, s.Units, s.Side == record.PlayerSide));
            }

            var map = new Heatmap(columns, rows);
            if (points.Count == 0)
                return map;

            // square cells so the map isn't stretched
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            foreach (var p in points)
            {
                minX = Math.Min(minX, p.x); maxX = Math.Max(maxX, p.x);
                minY = Math.Min(minY, p.y); maxY = Math.Max(maxY, p.y);
            }

            float cell = Math.Max(Math.Max((maxX - minX) / columns, (maxY - minY) / rows), 1f);
            // center the used area in the grid
            map.MinX = (minX + maxX) / 2 - cell * columns / 2;
            map.MinY = (minY + maxY) / 2 - cell * rows / 2;
            map.CellSize = cell;

            foreach (var p in points)
            {
                int col = Clamp((int)((p.x - map.MinX) / cell), columns);
                int row = rows - 1 - Clamp((int)((p.y - map.MinY) / cell), rows);
                if (p.player)
                    map.Player[row, col] += p.weight;
                else
                    map.Enemy[row, col] += p.weight;
            }

            float max = 0;
            foreach (var v in map.Player) max = Math.Max(max, v);
            foreach (var v in map.Enemy) max = Math.Max(max, v);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    map.Player[r, c] /= max;
                    map.Enemy[r, c] /= max;
                }
            }

            return map;
        }

        private static int Clamp(int value, int count) => Math.Max(0, Math.Min(count - 1, value));
    }
}
