using System;
using Tactica.Core.Analysis;
using TaleWorlds.Library;

namespace Tactica.UI
{
    public class HeatmapRowVM : ViewModel
    {
        public HeatmapRowVM(int columns)
        {
            Cells = new MBBindingList<HeatmapCellVM>();
            for (int i = 0; i < columns; i++)
                Cells.Add(new HeatmapCellVM());
        }

        [DataSourceProperty] public MBBindingList<HeatmapCellVM> Cells { get; }
    }

    public class HeatmapCellVM : ViewModel
    {
        private float _playerAlpha;
        private float _enemyAlpha;

        public void Set(float player, float enemy)
        {
            PlayerAlpha = ToAlpha(player);
            EnemyAlpha = ToAlpha(enemy);
        }

        // sqrt so a cell with a few deaths is still visible next to the busiest one
        private static float ToAlpha(float value) => value <= 0 ? 0 : 0.15f + 0.85f * (float)Math.Sqrt(value);

        [DataSourceProperty]
        public float PlayerAlpha
        {
            get => _playerAlpha;
            set { if (value != _playerAlpha) { _playerAlpha = value; OnPropertyChangedWithValue(value); } }
        }

        [DataSourceProperty]
        public float EnemyAlpha
        {
            get => _enemyAlpha;
            set { if (value != _enemyAlpha) { _enemyAlpha = value; OnPropertyChangedWithValue(value); } }
        }
    }

    internal static class HeatmapGrid
    {
        // reuses the existing cells so the whole grid isn't rebuilt every refresh
        public static void Fill(MBBindingList<HeatmapRowVM> rows, Heatmap map)
        {
            if (rows.Count != map.Rows || (rows.Count > 0 && rows[0].Cells.Count != map.Columns))
            {
                rows.Clear();
                for (int r = 0; r < map.Rows; r++)
                    rows.Add(new HeatmapRowVM(map.Columns));
            }

            for (int r = 0; r < map.Rows; r++)
            {
                for (int c = 0; c < map.Columns; c++)
                    rows[r].Cells[c].Set(map.Player[r, c], map.Enemy[r, c]);
            }
        }
    }
}
