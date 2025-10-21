using SFML.Graphics;
using SFML.System;

public class DFSMazeGenerator
{
    private Stack<Vector2i> _stack = new Stack<Vector2i>();
    private Stack<List<Direction>> _dirStack = new Stack<List<Direction>>();
    private Random _random = new Random();

    public void GenerateMaze(MazeCell[][] mazeTable, int rows, int columns, ref Vector2i startPoint, ref Vector2i endPoint)
    {
        ClearMazeTable(mazeTable, rows, columns);
        ClearStacks();

        Vector2i seedPoint = new Vector2i(_random.Next(1, columns - 1), _random.Next(1, rows - 1));
        SetCellParameters(mazeTable[seedPoint.Y][seedPoint.X], true, MazeCellType.Path, AppConsts.MazeBackgroundColor);

        _stack.Push(seedPoint);
        _dirStack.Push(CreateShuffledDirections());

        while (_stack.Count > 0)
        {
            Vector2i currentPoint = _stack.Peek();
            List<Direction> directions = _dirStack.Peek();

            if (directions.Count == 0)
            {
                _stack.Pop();
                _dirStack.Pop();
                continue;
            }

            Direction dir = directions.First();
            directions.RemoveAt(0);

            BreakWall(mazeTable, rows, columns, dir, currentPoint);
        }

        ClearVisited(mazeTable, rows, columns);

        startPoint = new Vector2i(1, rows - 2);
        endPoint = new Vector2i(columns - 2, 1);
        SetCellParameters(mazeTable[startPoint.Y][startPoint.X], true, MazeCellType.StartPoint, AppConsts.StartPointColor);
        SetCellParameters(mazeTable[endPoint.Y][endPoint.X], false, MazeCellType.EndPoint, AppConsts.EndPointColor);
    }

    private void BreakWall(MazeCell[][] mazeTable, int rows, int columns, Direction direction, Vector2i currentPos)
    {
        Vector2i wallPos = currentPos;
        Vector2i nextPos = currentPos;

        switch (direction)
        {
            case Direction.Left: wallPos.X -= 1; nextPos.X -= 2; break;
            case Direction.Right: wallPos.X += 1; nextPos.X += 2; break;
            case Direction.Up: wallPos.Y -= 1; nextPos.Y -= 2; break;
            case Direction.Down: wallPos.Y += 1; nextPos.Y += 2; break;
        }

        if (nextPos.Y < 0 || nextPos.Y >= rows || nextPos.X < 0 || nextPos.X >= columns) return;

        if (!mazeTable[nextPos.Y][nextPos.X].IsVisited)
        {
            SetCellParameters(mazeTable[wallPos.Y][wallPos.X], true, MazeCellType.Path, AppConsts.MazeBackgroundColor);
            SetCellParameters(mazeTable[nextPos.Y][nextPos.X], true, MazeCellType.Path, AppConsts.MazeBackgroundColor);

            _stack.Push(nextPos);
            _dirStack.Push(CreateShuffledDirections());
        }
    }

    private void ClearMazeTable(MazeCell[][] mazeTable, int rows, int columns)
    {
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                mazeTable[i][j].Id = MazeCellType.Wall;
                mazeTable[i][j].Color = AppConsts.MazeWallColor;
                mazeTable[i][j].IsVisited = false;
                mazeTable[i][j].IsChecked = false;
            }
        }
    }

    private void ClearVisited(MazeCell[][] mazeTable, int rows, int columns)
    {
        foreach (var row in mazeTable)
            foreach (var cell in row)
                cell.IsVisited = false;
    }

    private List<Direction> CreateShuffledDirections()
    {
        var directions = Enum.GetValues(typeof(Direction))
                             .Cast<Direction>()
                             .Where(d => d != Direction.None)
                             .ToList();
        return directions.OrderBy(d => _random.Next()).ToList();
    }

    private void SetCellParameters(MazeCell mazeCell, bool visited, MazeCellType id, Color color)
    {
        mazeCell.IsVisited = visited;
        mazeCell.Id = id;
        mazeCell.Color = color;
    }

    private void ClearStacks()
    {
        _stack.Clear();
        _dirStack.Clear();
    }
}