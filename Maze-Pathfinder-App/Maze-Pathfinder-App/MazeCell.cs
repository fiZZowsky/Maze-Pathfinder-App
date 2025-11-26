using SFML.Graphics;
using SFML.System;

public class MazeCell : Drawable
{
    protected RectangleShape Shape;

    public MazeCellType Id { get; set; }
    public bool IsVisited { get; set; }
    public bool IsChecked { get; set; }

    public Direction ComesFrom { get; set; }

    public Vector2f Position
    {
        get => Shape.Position;
        set => Shape.Position = value;
    }

    public Vector2f Size
    {
        get => Shape.Size;
        set => Shape.Size = value;
    }

    public Color Color
    {
        get => Shape.FillColor;
        set => Shape.FillColor = value;
    }

    public MazeCell()
    {
        Shape = new RectangleShape();
        ComesFrom = Direction.None;
    }

    public MazeCell(MazeCell other)
    {
        this.Shape = new RectangleShape(other.Size)
        {
            Position = other.Position,
            FillColor = other.Color
        };
        this.Id = other.Id;
        this.IsVisited = other.IsVisited;
        this.IsChecked = other.IsChecked;
        this.ComesFrom = other.ComesFrom;
    }

    public void Draw(RenderTarget target, RenderStates states)
    {
        target.Draw(Shape, states);
    }
}