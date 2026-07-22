class Board
{
    public int Width { get; private set; }
    public int Height { get; private set; }

    public Board(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public bool IsWall(Point point)
    {
        return point.X <= 0 || point.X >= Width - 1 || point.Y <= 0 || point.Y >= Height - 1;
    }
}
