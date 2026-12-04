using Raylib_cs;
using static Raylib_cs.Raylib;

namespace warriors
{
    static class TimeScale
    {
        static int coef = 1;
        public static float dt = GetFrameTime() * coef;
    }
}
