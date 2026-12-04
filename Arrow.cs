
using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace warriors
{
    public class Arrow
    {
        public bool isIAlive = true;
        const int radius = 4;
        private Color color = Color.Gray;
        private int speed = 200;
        private int damage = 10;
        private Team team;
        private int facingAngleDeg;
        private Vector2 position;
        public Arrow(Team team, int facingAngleDeg, Vector2 position)
        {
            this.team = team;
            this.facingAngleDeg = facingAngleDeg;
            this.position = position;
        }
        public void Update()
        {
            UpdatePosition();
            IsOutOfBounds();
            DrawMe();
        }

        private void UpdatePosition()
        {
            float facingAngleRad = facingAngleDeg * MathUtills.DegToRad;
            float speedPerFrame = speed * TimeScale.dt;
            float dx = speedPerFrame * MathF.Cos(facingAngleRad);
            float dy = speedPerFrame * MathF.Sin(facingAngleRad);
            position = new Vector2(position.X + dx, position.Y + dy);
        }
        private void IsOutOfBounds()
        {
            if (position.X < 0 || position.X > 1600 || position.Y < 0 || position.Y > 1600) isIAlive = false;
        }

        public void DrawMe()
        {
            DrawCircleV(position, radius, color);
        }
    }
}
