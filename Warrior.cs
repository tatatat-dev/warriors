
using System.Numerics;
using System.Security.Cryptography;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace warriors
{
    public abstract class Warrior
    {
        public Random rng = new Random();

        protected int health;
        protected int damage;
        protected int speed;
        protected Vector2 position;
        protected int radius;
        protected Team team;
        protected int facingAngleDeg;
        protected Color color;

        public virtual void Update()
        {

        }

        protected virtual void DrawMe()
        {

        }
    }

    public class Bow : Warrior
    {
        

        public Bow(Vector2 position, Team team)
        {
            health = 50;
            damage = 10;
            speed = 0;
            this.position = position;
            radius = 30;
            this.team = team;
            facingAngleDeg = 0;
            color = TeamColors.GetColor(this.team);
        }

        private Vector2 bowPose = new Vector2();
        private int bowRadius = 10;
        private int HatRadius = 20;
        private Color bowColor = Color.Brown;

        private void Shoot()
        {
            ProjectileManager.AddArrow(bowPose,facingAngleDeg,team);
        }
        public override void Update()
        {
            facingAngleDeg += 1;
            if (rng.Next(0, 60) == 0) Shoot();
            DrawMe();
        }

        protected override void DrawMe()
        {

            DrawCircleV(position, radius, color);
            UpdateBowPose();
            DrawBow();
            DrawHat();

        }

        private void UpdateBowPose()
        {
            float facingAngleRad = facingAngleDeg * MathUtills.DegToRad;
            float dx = radius * MathF.Cos(facingAngleRad);
            float dy = radius * MathF.Sin(facingAngleRad);
            bowPose = new Vector2(dx + position.X, dy + position.Y);
        }
        private void DrawBow()
        {
            DrawCircleV(bowPose, bowRadius, bowColor);
        }
        private void DrawHat()
        {
            float facingAngleRad = facingAngleDeg * MathUtills.DegToRad;
            float dx = -(radius-radius/3) * MathF.Cos(facingAngleRad);
            float dy = -(radius-radius/3) * MathF.Sin(facingAngleRad);
            Vector2 hatPose = new Vector2(dx + position.X,dy + position.Y);
            DrawPoly(hatPose, 3, HatRadius, 180 + facingAngleDeg, Color.Green);
        }
    }
}
