using SugarDefense.Data;
using UnityEngine;

namespace SugarDefense.Combat
{
    public readonly struct RangePreviewStyle
    {
        public RangePreviewStyle(float diameter, Color fillColor, Color ringColor)
        {
            Diameter = diameter;
            FillColor = fillColor;
            RingColor = ringColor;
        }

        public float Diameter { get; }
        public Color FillColor { get; }
        public Color RingColor { get; }

        public static RangePreviewStyle ForTower(TowerDefinition tower)
        {
            Color fill = new Color(tower.PrimaryColor.r, tower.PrimaryColor.g, tower.PrimaryColor.b, 0.10f);
            Color ring = new Color(tower.PrimaryColor.r, tower.PrimaryColor.g, tower.PrimaryColor.b, 0.34f);
            return new RangePreviewStyle(tower.Range * 2f, fill, ring);
        }
    }
}
