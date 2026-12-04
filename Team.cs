
using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;
namespace warriors
{
    public enum Team
    {
        None,
        Red,
        Blue,
        Green,
        Yellow,
        Wild
    }

    public static class TeamColors
    {
        public static Color GetColor(Team team)
        {
            if (team == Team.None) return Color.White;
            if (team == Team.Red) return Color.Red;
            if (team == Team.Blue) return Color.Blue;
            if (team == Team.Green) return Color.Green;
            if (team == Team.Yellow) return Color.Yellow;
            return Color.LightGray;
        }
    }
}
