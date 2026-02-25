using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class Point
{
    public int X { get; set; }
    public int Y { get; set; }
    public ConsoleColor Color { get; set; }

    public Point(int x, int y, ConsoleColor color = ConsoleColor.White)
    {
        X = x;
        Y = y;
        Color = color;
    }
}