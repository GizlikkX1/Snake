using System.Collections.Generic;

class Snake
{
    public List<Point> Body { get; private set; }
    public Direction CurrentDirection { get; set; }
    public Direction NextDirection { get; set; }
    public bool Alive { get; set; }

    public Snake(int startX, int startY)
    {
        Body = new List<Point>();
        Body.Add(new Point(startX, startY));
        Body.Add(new Point(startX - 1, startY));
        Body.Add(new Point(startX - 2, startY));
        CurrentDirection = Direction.Right;
        NextDirection = Direction.Right;
        Alive = true;
    }

    public Point Head
    {
        get { return Body[0]; }
    }

    public void Move()
    {
        CurrentDirection = NextDirection;
        Point newHead = Head;

        switch (CurrentDirection)
        {
            case Direction.Up:
                newHead = new Point(Head.X, Head.Y - 1);
                break;
            case Direction.Down:
                newHead = new Point(Head.X, Head.Y + 1);
                break;
            case Direction.Left:
                newHead = new Point(Head.X - 1, Head.Y);
                break;
            case Direction.Right:
                newHead = new Point(Head.X + 1, Head.Y);
                break;
        }

        Body.Insert(0, newHead);
        Body.RemoveAt(Body.Count - 1);
    }

    public void Grow()
    {
        Body.Add(Body[Body.Count - 1]);
    }

    public bool CollidesWithSelf()
    {
        for (int i = 1; i < Body.Count; i++)
        {
            if (Head == Body[i])
                return true;
        }
        return false;
    }

    public bool Occupies(Point point)
    {
        foreach (Point p in Body)
        {
            if (p == point)
                return true;
        }
        return false;
    }
}
