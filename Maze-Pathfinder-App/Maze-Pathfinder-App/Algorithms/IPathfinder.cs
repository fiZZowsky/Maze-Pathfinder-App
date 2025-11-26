using SFML.System;

public interface IPathfinder
{
    void FindRoad(MazeCell[][] mazeTable, int rows, int columns, Vector2i startPoint, Vector2i endPoint);
    void DrawRoad(MazeCell[][] mazeTable, int rows, int columns, Vector2i startPoint);
    void Start();
    void Stop();
    void Reset();
    bool IsRunning { get; }
    bool IsExitFound { get; }
    int Steps { get; }
}