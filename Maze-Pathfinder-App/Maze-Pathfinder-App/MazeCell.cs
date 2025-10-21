// MazeCell.cs
using SFML.Graphics;
using SFML.System;

public class MazeCell : Drawable
{
    // Kształt reprezentujący komórkę, hermetyzowany
    protected RectangleShape Shape;

    // --- Właściwości logiczne komórki ---
    public MazeCellType Id { get; set; }
    public bool IsVisited { get; set; }
    public bool IsChecked { get; set; }

    // ⭐ NOWA WŁAŚCIWOŚĆ: Przechowuje kierunek, z którego algorytm wszedł do tej komórki.
    public Direction ComesFrom { get; set; }

    // --- Właściwości wizualne (proxy do Shape) ---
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

    // --- Konstruktory ---
    public MazeCell()
    {
        Shape = new RectangleShape();
        // Ustaw domyślny kierunek
        ComesFrom = Direction.None;
    }

    public MazeCell(MazeCell other)
    {
        // Musimy stworzyć NOWY kształt, a nie kopiować referencję
        this.Shape = new RectangleShape(other.Size)
        {
            Position = other.Position,
            FillColor = other.Color
        };
        this.Id = other.Id;
        this.IsVisited = other.IsVisited;
        this.IsChecked = other.IsChecked;
        this.ComesFrom = other.ComesFrom; // ⭐ Kopiujemy nową właściwość
    }

    // --- Metoda rysująca ---
    public void Draw(RenderTarget target, RenderStates states)
    {
        target.Draw(Shape, states);
    }
}