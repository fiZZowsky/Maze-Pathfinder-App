using SFML.Graphics;
using SFML.System;

public class TimeTracker : Drawable
{
    private Text _displayText;
    private Time _searchTime;
    private Time _drawTime;
    
    private bool _isSearching;
    private bool _isDrawing;
    private int _stepsCount;

    public TimeTracker(Font font, Vector2f position)
    {
        _searchTime = Time.Zero;
        _drawTime = Time.Zero;
        _isSearching = false;
        _isDrawing = false;
        _stepsCount = 0;

        _displayText = new Text
        {
            Font = font,
            CharacterSize = 16,
            FillColor = Color.White,
            Position = position,
            LineSpacing = 1.5f
        };

        UpdateText();
    }
    
    public void Update(Time deltaTime, bool isSearching, bool isDrawing, int steps)
    {
        bool needsTextUpdate = false;

        if (_stepsCount != steps)
        {
            _stepsCount = steps;
            needsTextUpdate = true;
        }

        if (isSearching && !_isSearching)
        {
            _isSearching = true;
        }

        if (isDrawing && !_isDrawing)
        {
            _isDrawing = true;
            _isSearching = false;
        }

        if (_isSearching)
        {
            _searchTime += deltaTime;
            needsTextUpdate = true;
        }
        else if (_isDrawing)
        {
            _drawTime += deltaTime;
            needsTextUpdate = true;
        }
        
        if (!isSearching && !isDrawing)
        {
            _isSearching = false;
            _isDrawing = false;
        }

        if (needsTextUpdate)
        {
            UpdateText();
        }
    }
    
    public void Reset()
    {
        _searchTime = Time.Zero;
        _drawTime = Time.Zero;
        _isSearching = false;
        _isDrawing = false;
        _stepsCount = 0;
        UpdateText();
    }

    private void UpdateText()
    {
        string searchString = _searchTime.AsSeconds().ToString("F2");
        string drawString = _drawTime.AsSeconds().ToString("F2");

        _displayText.DisplayedString = $"Czas szukania:  {searchString}s\n" +
                                       $"Czas rysowania: {drawString}s\n" +
                                       $"Liczba kroków:  {_stepsCount}";
    }

    public void Draw(RenderTarget target, RenderStates states)
    {
        target.Draw(_displayText, states);
    }
}