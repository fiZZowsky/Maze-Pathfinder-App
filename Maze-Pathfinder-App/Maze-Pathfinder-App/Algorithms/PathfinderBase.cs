using SFML.System;
using System.Diagnostics;

public abstract class PathfinderBase : IPathfinder
{
    protected Vector2i _tmpPoint;
    protected int _steps;
    protected int _visitedCellsCount;
    private bool _initializedWithStartData;

    public bool IsRunning { get; protected set; }
    public bool IsExitFound { get; protected set; }
    public int Steps => _visitedCellsCount;

    protected abstract void AddPoint(Vector2i point);
    protected abstract Vector2i GetNextPoint();
    protected abstract int PointsCount { get; }
    protected abstract void ClearPoints();

    public PathfinderBase()
    {
        Stop();
    }

    public void Start() => IsRunning = true;

    public virtual void Stop()
    {
        IsRunning = false;
        _initializedWithStartData = false;
        IsExitFound = false;
        _tmpPoint = new Vector2i(-1, -1);
        ClearPoints();
    }
    
    public void FindRoad(MazeCell[][] mazeTable, int rows, int columns, Vector2i startPoint, Vector2i endPoint)
    {
        if (!IsRunning) return;

        if (!_initializedWithStartData)
        {
            mazeTable[startPoint.Y][startPoint.X].IsVisited = true;
            AddPoint(startPoint);
            _steps = 0;
            _visitedCellsCount = 0;
            _initializedWithStartData = true;
        }

        if (IsExitFound) return;
        if (PointsCount == 0)
        {
            Stop();
            return;
        }

        Vector2i point = GetNextPoint();

        if (point == endPoint)
        {
            _tmpPoint = point;
            IsExitFound = true;
            return;
        }

        CheckChamber(mazeTable, rows, columns, Direction.Left, new Vector2i(point.X - 1, point.Y));
        CheckChamber(mazeTable, rows, columns, Direction.Right, new Vector2i(point.X + 1, point.Y));
        CheckChamber(mazeTable, rows, columns, Direction.Up, new Vector2i(point.X, point.Y - 1));
        CheckChamber(mazeTable, rows, columns, Direction.Down, new Vector2i(point.X, point.Y + 1));
    }
    
    protected void CheckChamber(MazeCell[][] mazeTable, int rows, int columns, Direction fromDirection, Vector2i pos)
    {
        if (pos.Y < 0 || pos.Y >= rows || pos.X < 0 || pos.X >= columns) return;

        var cell = mazeTable[pos.Y][pos.X];
        if (cell.Id == MazeCellType.Wall || cell.Id == MazeCellType.StartPoint || cell.IsChecked) return;

        if (cell.Id == MazeCellType.Path)
        {
            cell.Color = AppConsts.MazeVisitedCellColor;
        }
        
        cell.ComesFrom = fromDirection;
        cell.IsChecked = true;

        _visitedCellsCount++;

        AddPoint(pos);
    }
    
    public void DrawRoad(MazeCell[][] mazeTable, int rows, int columns, Vector2i startPoint)
    {
        if (_tmpPoint == startPoint)
        {
            Debug.WriteLine($"Znaleziono drogę! Liczba kroków: {_steps}");
            Stop();
            return;
        }

        var currentCell = mazeTable[_tmpPoint.Y][_tmpPoint.X];
        if (!currentCell.IsVisited)
        {
            currentCell.IsVisited = true;
            currentCell.Color = AppConsts.MazeTrackColor;
            _steps++;
            
            switch (currentCell.ComesFrom)
            {
                case Direction.Left: _tmpPoint.X += 1; break;
                case Direction.Right: _tmpPoint.X -= 1; break;
                case Direction.Up: _tmpPoint.Y += 1; break;
                case Direction.Down: _tmpPoint.Y -= 1; break;
            }
        }
    }

    public void Reset()
    {
        _visitedCellsCount = 0;
        _steps = 0;
        Stop();
    }
}