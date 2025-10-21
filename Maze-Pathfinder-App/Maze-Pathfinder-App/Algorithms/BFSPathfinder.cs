using SFML.System;
using System.Collections.Generic;

public class BFSPathfinder : PathfinderBase
{
    private Queue<Vector2i> _queue = new Queue<Vector2i>();

    protected override void AddPoint(Vector2i point) => _queue.Enqueue(point);
    protected override Vector2i GetNextPoint() => _queue.Dequeue();
    protected override int PointsCount => _queue.Count;
    protected override void ClearPoints() => _queue.Clear();
}