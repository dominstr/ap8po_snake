using SnakeGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

public enum Direction { Up, Down, Left, Right }

public class Snake
{
    public Point Head { get; private set; }
    public List<Point> Body { get; private set; }
    public Direction CurrentDirection { get; set; }

    public Snake(int x, int y)
    {
        Head = new Point(x, y, ConsoleColor.Red);
        Body = new List<Point>();
        CurrentDirection = Direction.Right;
    }

    public void Move()
    {
        Body.Add(new Point(Head.X, Head.Y, ConsoleColor.Green));
        switch (CurrentDirection)
        {
            case Direction.Up: 
                Head.Y--; 
                break;
            case Direction.Down: 
                Head.Y++; 
                break;
            case Direction.Left: 
                Head.X--; 
                break;
            case Direction.Right: 
                Head.X++; 
                break;
        }
    }

    public void TrimBody(int score)
    {
        if (Body.Count >= score)
            Body.RemoveAt(0);
    }
}
