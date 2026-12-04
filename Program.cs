using Raylib_cs;
using System.Numerics;
using warriors;
using static Raylib_cs.Raylib;

int windowWidth = 1600;
int windowHeight = 900;
string windowName = "warriors";
InitWindow(windowWidth, windowHeight, windowName);
SetTargetFPS(60);

Bow slavik = new Bow(new Vector2(800, 450), Team.Wild);

while (!WindowShouldClose())
{
    BeginDrawing();
    ClearBackground(Color.White);
    ProjectileManager.UpdateAll();
    slavik.Update();
    EndDrawing();
}

WindowShouldClose();