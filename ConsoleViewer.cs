using System;
using System.Collections.Generic;
using System.Text;

namespace _20261228_AgregationDemo
{
    public class ConsoleViewer
    {
        public static void Drow(Point p)
        {
            ConsoleColor oldColor = Console.ForegroundColor;
            int oldX = Console.CursorLeft;
            int oldY = Console.CursorTop;

            Console.ForegroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(p.X, p.Y);
            Console.Write($"({p.X}, {p.Y})");

            Console.SetCursorPosition(oldX, oldY);
            Console.ForegroundColor = oldColor;
        }

        public static void Drow(Polyline p)
        {
            for (int i = 0; i < p.PointsCount; i++)
            {
                //Drow(p.GetPoint(i));
                Drow(p[i]);
            }
        }
    }
}
