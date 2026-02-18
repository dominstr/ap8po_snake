using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace SnakeGame
{
    public enum Direction { Up, Down, Left, Right }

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
                case Direction.Up: Head.Y--; break;
                case Direction.Down: Head.Y++; break;
                case Direction.Left: Head.X--; break;
                case Direction.Right: Head.X++; break;
            }
        }

        public void TrimBody(int score)
        {
            if (Body.Count >= score)
                Body.RemoveAt(0);
        }
    }

    public class Game
    {
        private int _screenWidth = 32;
        private int _screenHeight = 16;
        private int _score = 5;
        private bool _isGameOver = false;
        private Random _random = new Random();

        private Snake _snake;
        private Point _food;

        public void Start()
        {
            Console.WindowWidth = _screenWidth;
            Console.WindowHeight = _screenHeight;
            Console.CursorVisible = false;

            _snake = new Snake(_screenWidth / 2, _screenHeight / 2);
            SpawnFood();

            while (!_isGameOver)
            {
                Draw();
                Input();
                Logic();
                Thread.Sleep(150);
            }

            Console.Clear();
            Console.WriteLine($"Game Over! Final Score: {_score}");
        }

        private void SpawnFood()
        {
            _food = new Point(_random.Next(1, _screenWidth - 2), _random.Next(1, _screenHeight - 2), ConsoleColor.Cyan);
        }

        private void Draw()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.White;
            for (int i = 0; i < _screenWidth; i++) { DrawAt(i, 0, "■"); DrawAt(i, _screenHeight - 1, "■"); }
            for (int i = 0; i < _screenHeight; i++) { DrawAt(0, i, "■"); DrawAt(_screenWidth - 1, i, "■"); }

            Console.ForegroundColor = _food.Color;
            DrawAt(_food.X, _food.Y, "■");

            Console.ForegroundColor = _snake.Head.Color;
            DrawAt(_snake.Head.X, _snake.Head.Y, "■");

            Console.ForegroundColor = ConsoleColor.Green;
            foreach (var segment in _snake.Body)
                DrawAt(segment.X, segment.Y, "■");
        }

        private void DrawAt(int x, int y, string symbol)
        {
            Console.SetCursorPosition(x, y);
            Console.Write(symbol);
        }

        private void Input()
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                _snake.CurrentDirection = key switch
                {
                    ConsoleKey.UpArrow when _snake.CurrentDirection != Direction.Down => Direction.Up,
                    ConsoleKey.DownArrow when _snake.CurrentDirection != Direction.Up => Direction.Down,
                    ConsoleKey.LeftArrow when _snake.CurrentDirection != Direction.Right => Direction.Left,
                    ConsoleKey.RightArrow when _snake.CurrentDirection != Direction.Left => Direction.Right,
                    _ => _snake.CurrentDirection
                };
            }
        }

        private void Logic()
        {
            _snake.Move();

            if (_snake.Head.X <= 0 || _snake.Head.X >= _screenWidth - 1 ||
                _snake.Head.Y <= 0 || _snake.Head.Y >= _screenHeight - 1)
            {
                _isGameOver = true;
                return;
            }

            if (_snake.Head.X == _food.X && _snake.Head.Y == _food.Y)
            {
                _score++;
                SpawnFood();
            }

            if (_snake.Body.Any(b => b.X == _snake.Head.X && b.Y == _snake.Head.Y)) { 
                _isGameOver = true;
                return;
            }
            else
            {
                _snake.TrimBody(_score);
            }
        }
    }

    class Program
    {
        static void Main() => new Game().Start();
    }
}