using System;
using System.Collections.Generic;
using Raylib_cs;
using System.Numerics;

namespace SpaceShooter
{
    // Define structural game objects
    struct Player
    {
        public Vector2 Position;
        public float Speed;
        public int Size;
    }

    struct Laser
    {
        public Vector2 Position;
        public float Speed;
        public bool Active;
    }

    struct Asteroid
    {
        public Vector2 Position;
        public float Speed;
        public int Size;
        public bool Active;
    }

    class Program
    {
        static void Main(string[] args)
        {
            const int screenWidth = 800;
            const int screenHeight = 600;
            Raylib.InitWindow(screenWidth, screenHeight, "Cosmic Defender - Raylib Engine");
            Raylib.SetTargetFPS(60);

            Random rand = new Random();
            int score = 0;
            bool gameOver = false;
            float spawnTimer = 0f;

            Player player = new Player
            {
                Position = new Vector2(screenWidth / 2, screenHeight - 50),
                Speed = 6.0f,
                Size = 30
            };

            List<Laser> lasers = new List<Laser>();
            List<Asteroid> asteroids = new List<Asteroid>();

            while (!Raylib.WindowShouldClose())
            {
                if (!gameOver)
                {
                    if (Raylib.IsKeyDown(KeyboardKey.Left) && player.Position.X > player.Size)
                        player.Position.X -= player.Speed;
                    if (Raylib.IsKeyDown(KeyboardKey.Right) && player.Position.X < screenWidth - player.Size)
                        player.Position.X += player.Speed;

                    if (Raylib.IsKeyPressed(KeyboardKey.Space))
                    {
                        lasers.Add(new Laser { Position = new Vector2(player.Position.X, player.Position.Y - 15), Speed = 8.0f, Active = true });
                    }

                    spawnTimer += Raylib.GetFrameTime();
                    if (spawnTimer >= 0.5f)
                    {
                        asteroids.Add(new Asteroid
                        {
                            Position = new Vector2(rand.Next(20, screenWidth - 20), -20),
                            Speed = rand.Next(3, 7),
                            Size = rand.Next(15, 35),
                            Active = true
                        });
                        spawnTimer = 0f;
                    }

                    for (int i = 0; i < lasers.Count; i++)
                    {
                        Laser l = lasers[i];
                        l.Position.Y -= l.Speed;
                        if (l.Position.Y < 0) l.Active = false;
                        lasers[i] = l;
                    }
                    lasers.RemoveAll(l => !l.Active);

                    for (int i = 0; i < asteroids.Count; i++)
                    {
                        Asteroid a = asteroids[i];
                        a.Position.Y += a.Speed;
                        if (a.Position.Y > screenHeight + 20) a.Active = false;
                        asteroids[i] = a;
                    }

                    for (int i = 0; i < asteroids.Count; i++)
                    {
                        if (!asteroids[i].Active) continue;

                        if (Raylib.CheckCollisionCircles(player.Position, player.Size / 2, asteroids[i].Position, asteroids[i].Size))
                        {
                            gameOver = true;
                        }

                        for (int j = 0; j < lasers.Count; j++)
                        {
                            if (!lasers[j].Active) continue;

                            if (Raylib.CheckCollisionCircleLine(asteroids[i].Position, asteroids[i].Size, lasers[j].Position, new Vector2(lasers[j].Position.X, lasers[j].Position.Y - 10)))
                            {
                                Asteroid a = asteroids[i]; a.Active = false; asteroids[i] = a;
                                Laser l = lasers[j]; l.Active = false; lasers[j] = l;
                                score += 100;
                            }
                        }
                    }
                    asteroids.RemoveAll(a => !a.Active);
                    lasers.RemoveAll(l => !l.Active);
                }
                else
                {
                    if (Raylib.IsKeyPressed(KeyboardKey.R))
                    {
                        asteroids.Clear();
                        lasers.Clear();
                        score = 0;
                        spawnTimer = 0f;
                        player.Position = new Vector2(screenWidth / 2, screenHeight - 50);
                        gameOver = false;
                    }
                }

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.Black);

                if (!gameOver)
                {
                    Raylib.DrawText($"SCORE: {score}", 10, 10, 20, Color.LightGray);

                    Raylib.DrawTriangle(
                        new Vector2(player.Position.X, player.Position.Y - player.Size),
                        new Vector2(player.Position.X - player.Size, player.Position.Y + player.Size),
                        new Vector2(player.Position.X + player.Size, player.Position.Y + player.Size),
                        Color.Lime
                    );

                    foreach (var laser in lasers)
                    {
                        Raylib.DrawLineEx(laser.Position, new Vector2(laser.Position.X, laser.Position.Y - 12), 3f, Color.SkyBlue);
                    }

                    foreach (var asteroid in asteroids)
                    {
                        Raylib.DrawCircleV(asteroid.Position, asteroid.Size, Color.DarkGray);
                    }
                }
                else
                {
                    Raylib.DrawText("MISSION FAILED", screenWidth / 2 - 140, screenHeight / 2 - 40, 36, Color.Red);
                    Raylib.DrawText($"Final Score: {score}", screenWidth / 2 - 80, screenHeight / 2 + 10, 24, Color.White);
                    Raylib.DrawText("Press 'R' to Restart Mission", screenWidth / 2 - 150, screenHeight / 2 + 50, 20, Color.DarkGray);
                }

                Raylib.EndDrawing();
            }

            Raylib.CloseWindow();
        }
    }
}
