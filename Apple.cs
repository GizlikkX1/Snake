using System;

class Apple
{
    public Point Position { get; private set; }
    private Random random;
    private int boardWidth;
    private int boardHeight;

    public Apple(int boardWidth, int boardHeight)
    {
        this.boardWidth = boardWidth;
        this.boardHeight = boardHeight;
        random = new Random();
    }

    public void Spawn(Snake snake)
    {
        do
        {
            Position = new Point(random.Next(1, boardWidth - 1), random.Next(1, boardHeight - 1));
        } while (snake.Occupies(Position));
    }
}
