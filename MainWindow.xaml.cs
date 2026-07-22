using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace SnakeWpf
{
    public partial class MainWindow : Window
    {
        private const int CellSize = 22;

        private Board board;
        private Snake snake;
        private Apple apple;
        private int score;
        private int speed;
        private bool paused;
        private bool gameOver;
        private DispatcherTimer timer;

        public MainWindow()
        {
            InitializeComponent();
            NewGame();
        }

        private void NewGame()
        {
            board = new Board(32, 22);
            int cx = board.Width / 2;
            int cy = board.Height / 2;
            snake = new Snake(cx, cy);
            apple = new Apple(board.Width, board.Height);
            apple.Spawn(snake);
            score = 0;
            speed = 150;
            paused = false;
            gameOver = false;

            GameCanvas.Width = board.Width * CellSize;
            GameCanvas.Height = board.Height * CellSize;

            PauseOverlay.Visibility = Visibility.Collapsed;
            GameOverOverlay.Visibility = Visibility.Collapsed;
            ScoreText.Text = "Score: 0";

            if (timer == null)
            {
                timer = new DispatcherTimer();
                timer.Tick += GameTick;
            }
            timer.Interval = TimeSpan.FromMilliseconds(speed);
            timer.Start();

            Render();
        }

        private void GameTick(object sender, EventArgs e)
        {
            if (paused || gameOver) return;

            snake.Move();

            if (board.IsWall(snake.Head) || snake.CollidesWithSelf())
            {
                gameOver = true;
                timer.Stop();
                ShowGameOver();
                return;
            }

            if (snake.Head == apple.Position)
            {
                snake.Grow();
                score += 10;
                apple.Spawn(snake);
                if (speed > 50) speed -= 2;
                timer.Interval = TimeSpan.FromMilliseconds(speed);
            }

            ScoreText.Text = "Score: " + score;
            Render();
        }

        private void Render()
        {
            GameCanvas.Children.Clear();

            DrawWalls();
            DrawApple(apple.Position.X, apple.Position.Y);

            for (int i = 1; i < snake.Body.Count; i++)
                DrawBody(snake.Body[i].X, snake.Body[i].Y, i);

            DrawHead(snake.Head.X, snake.Head.Y);
        }

        private void DrawWalls()
        {
            for (int x = 0; x < board.Width; x++)
            {
                GameCanvas.Children.Add(MakeWall(x, 0));
                GameCanvas.Children.Add(MakeWall(x, board.Height - 1));
            }
            for (int y = 1; y < board.Height - 1; y++)
            {
                GameCanvas.Children.Add(MakeWall(0, y));
                GameCanvas.Children.Add(MakeWall(board.Width - 1, y));
            }
        }

        private Rectangle MakeWall(int x, int y)
        {
            return new Rectangle
            {
                Width = CellSize,
                Height = CellSize,
                Fill = new SolidColorBrush(Color.FromRgb(30, 41, 59)),
                Stroke = new SolidColorBrush(Color.FromRgb(51, 65, 85)),
                StrokeThickness = 0.5
            }.Place(x * CellSize, y * CellSize);
        }

        private void DrawHead(int x, int y)
        {
            double px = x * CellSize;
            double py = y * CellSize;

            GameCanvas.Children.Add(new Rectangle
            {
                Width = CellSize - 2,
                Height = CellSize - 2,
                Fill = new SolidColorBrush(Color.FromRgb(74, 222, 128)),
                Stroke = new SolidColorBrush(Color.FromRgb(34, 197, 94)),
                StrokeThickness = 1.5,
                RadiusX = 4,
                RadiusY = 4
            }.Place(px + 1, py + 1));

            double es = 3.5;
            double m = 5;

            switch (snake.CurrentDirection)
            {
                case Direction.Right:
                    AddEye(px + CellSize - m - es, py + m);
                    AddEye(px + CellSize - m - es, py + CellSize - m - es);
                    break;
                case Direction.Left:
                    AddEye(px + m, py + m);
                    AddEye(px + m, py + CellSize - m - es);
                    break;
                case Direction.Up:
                    AddEye(px + m, py + m);
                    AddEye(px + CellSize - m - es, py + m);
                    break;
                case Direction.Down:
                    AddEye(px + m, py + CellSize - m - es);
                    AddEye(px + CellSize - m - es, py + CellSize - m - es);
                    break;
            }
        }

        private void AddEye(double left, double top)
        {
            GameCanvas.Children.Add(new Ellipse
            {
                Width = 3.5,
                Height = 3.5,
                Fill = Brushes.White
            }.Place(left, top));
        }

        private void DrawBody(int x, int y, int index)
        {
            var color = index % 2 == 0
                ? new SolidColorBrush(Color.FromRgb(34, 197, 94))
                : new SolidColorBrush(Color.FromRgb(22, 163, 74));

            GameCanvas.Children.Add(new Rectangle
            {
                Width = CellSize - 4,
                Height = CellSize - 4,
                Fill = color,
                RadiusX = 3,
                RadiusY = 3
            }.Place(x * CellSize + 2, y * CellSize + 2));
        }

        private void DrawApple(int x, int y)
        {
            double px = x * CellSize;
            double py = y * CellSize;
            double s = CellSize;

            GameCanvas.Children.Add(new Ellipse
            {
                Width = s * 0.7,
                Height = s * 0.7,
                Fill = new SolidColorBrush(Color.FromRgb(239, 68, 68)),
                Stroke = new SolidColorBrush(Color.FromRgb(220, 38, 38)),
                StrokeThickness = 1
            }.Place(px + s * 0.15, py + s * 0.2));

            GameCanvas.Children.Add(new Ellipse
            {
                Width = 4,
                Height = 3,
                Fill = new SolidColorBrush(Color.FromRgb(252, 165, 165))
            }.Place(px + 5, py + 5));

            GameCanvas.Children.Add(new Rectangle
            {
                Width = 2,
                Height = 5,
                Fill = new SolidColorBrush(Color.FromRgb(34, 197, 94))
            }.Place(px + s / 2 - 1, py + 1));
        }

        private void ShowGameOver()
        {
            FinalScoreText.Text = "Final Score: " + score;
            GameOverOverlay.Visibility = Visibility.Visible;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (gameOver)
            {
                if (e.Key == Key.R) NewGame();
                else if (e.Key == Key.Escape) Close();
                return;
            }

            if (e.Key == Key.P)
            {
                paused = !paused;
                PauseOverlay.Visibility = paused ? Visibility.Visible : Visibility.Collapsed;
                return;
            }

            if (e.Key == Key.Escape)
            {
                Close();
                return;
            }

            if (paused) return;

            switch (e.Key)
            {
                case Key.Up:
                case Key.W:
                    if (snake.CurrentDirection != Direction.Down)
                        snake.NextDirection = Direction.Up;
                    break;
                case Key.Down:
                case Key.S:
                    if (snake.CurrentDirection != Direction.Up)
                        snake.NextDirection = Direction.Down;
                    break;
                case Key.Left:
                case Key.A:
                    if (snake.CurrentDirection != Direction.Right)
                        snake.NextDirection = Direction.Left;
                    break;
                case Key.Right:
                case Key.D:
                    if (snake.CurrentDirection != Direction.Left)
                        snake.NextDirection = Direction.Right;
                    break;
            }
        }
    }

    static class ShapeExtensions
    {
        public static T Place<T>(this T shape, double left, double top) where T : UIElement
        {
            Canvas.SetLeft(shape, left);
            Canvas.SetTop(shape, top);
            return shape;
        }
    }
}
