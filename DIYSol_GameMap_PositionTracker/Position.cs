using System;
using System.Collections.Generic;
using System.Text;

namespace DIYSol_GameMap_PositionTracker
{
    public struct Position
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void Move(string direction)
        {
            // move up, down, left, or right by 1 unit
            // optional: prevent moving outside a 10x10 grid (0 to 9)
            switch (direction.ToLower())
            {
                case "up":
                    if (Y < 9)
                        Y++;
                    else
                        Console.WriteLine("boundary reached: cannot move up.");
                    break;
                case "down":
                    if (Y > 0)
                        Y--;
                    else
                        Console.WriteLine("boundary reached: cannot move down.");
                    break;
                case "left":
                    if (X > 0)
                        X--;
                    else
                        Console.WriteLine("boundary reached: cannot move left.");
                    break;
                case "right":
                    if (X < 9)
                        X++;
                    else
                        Console.WriteLine("boundary reached: cannot move right.");
                    break;
                default:
                    Console.WriteLine("invalid command.");
                    break;
            }
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
}
