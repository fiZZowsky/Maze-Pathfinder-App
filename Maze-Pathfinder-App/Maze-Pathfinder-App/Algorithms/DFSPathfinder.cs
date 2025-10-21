using SFML.System;
using System.Collections.Generic;

public class DFSPathfinder : PathfinderBase
{
    private Stack<Vector2i> _stack = new Stack<Vector2i>();

    protected override void AddPoint(Vector2i point) => _stack.Push(point);
    protected override Vector2i GetNextPoint() => _stack.Pop();
    protected override int PointsCount => _stack.Count;
    protected override void ClearPoints() => _stack.Clear();
}