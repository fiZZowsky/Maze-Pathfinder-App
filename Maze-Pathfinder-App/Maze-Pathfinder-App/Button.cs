using SFML.Graphics;
using SFML.System;
using SFML.Window;
using System;

public class Button : Drawable
{
    private RectangleShape _buttonShape;
    private Sprite _buttonSprite;
    private Texture _texture;
    
    public Action OnClick { get; set; }
    
    public Vector2f Position => _buttonShape.Position;
    public Vector2f Size => _buttonShape.Size;

    public Button(string texturePath, Vector2f position, Color outlineColor, Vector2f buttonSize)
    {
        _texture = new Texture(texturePath);
        _buttonSprite = new Sprite(_texture)
        {
            Position = position,
            Scale = new Vector2f(buttonSize.X / _texture.Size.X, buttonSize.Y / _texture.Size.Y)
        };
        _buttonShape = new RectangleShape(buttonSize)
        {
            Position = position
        };
    }
    
    public bool IsClicked(Vector2f mousePosition)
    {
        return _buttonShape.GetGlobalBounds().Contains(mousePosition.X, mousePosition.Y);
    }

    public FloatRect GetGlobalBounds() => _buttonShape.GetGlobalBounds();

    public void Draw(RenderTarget target, RenderStates states)
    {
        if (_buttonSprite.Texture != null)
        {
            target.Draw(_buttonSprite, states);
        }
    }
}