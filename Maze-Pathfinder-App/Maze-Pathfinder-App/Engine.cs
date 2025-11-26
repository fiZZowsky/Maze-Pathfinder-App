using SFML.Graphics;
using SFML.System;
using SFML.Window;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using static SFML.Window.Mouse;

public class Engine
{
    private EditMode _mode;
    private bool _engineRunning;

    private RenderWindow _window;
    private MazeCell[][] _mazeTable;
    private MazeCell[][] _mazeTableCopy;
    private Vector2f _mousePosition;

    private Clock _clock;
    private float _elapsedTime;

    private List<Button> _buttons;

    private readonly BFSPathfinder _bfsPathfinder = new BFSPathfinder();
    private readonly DFSPathfinder _dfsPathfinder = new DFSPathfinder();
    private IPathfinder _currentPathfinder;
    private Button _bfsButton;
    private Button _dfsButton;
    private Font _font;
    private TimeTracker _timeTracker;

    private readonly DFSMazeGenerator _dfsMazeGenerator = new DFSMazeGenerator();

    private Vector2i _startPoint;
    private Vector2i _endPoint;

    private MazeSize _mazeSizeType;
    private int _mazeTableRows;
    private int _mazeTableColumns;
    private int _mazeTableCellSize;

    private int _mazeAreaWidth;
    private int _mazeAreaHeight;

    private bool _isAlgorithmRunning;

    private readonly RectangleShape _buttonIllumination;
    private readonly RectangleShape _buttonSelection;

    public Engine()
    {
        _mode = EditMode.PutWall;
        SetMazeParameters(MazeSize.Small, AppConsts.SmallMazeRows, AppConsts.SmallMazeColumns, AppConsts.SmallMazeCellSize);

        _mazeTable = ArrayRepository.CreateTwoDimArray<MazeCell>(_mazeTableRows, _mazeTableColumns);
        _mazeTableCopy = ArrayRepository.CreateTwoDimArray<MazeCell>(_mazeTableRows, _mazeTableColumns);

        _buttonIllumination = new RectangleShape { FillColor = new Color(128, 128, 128, 128) };
        _buttonSelection = new RectangleShape { FillColor = new Color(0, 128, 0, 128) };
    }

    public void Start()
    {
        Initialize();
        StartMainLoop();
    }

    public void Stop()
    {
        _engineRunning = false;
    }

    private void Initialize()
    {
        _window = new RenderWindow(new VideoMode(AppConsts.AppWidth, AppConsts.AppHeight), AppConsts.AppTitle);
        _engineRunning = true;
        _isAlgorithmRunning = false;

        _window.Closed += (sender, args) => { Stop(); _window.Close(); };
        _window.KeyPressed += (sender, args) => {
            if (args.Code == Keyboard.Key.Escape) { Stop(); _window.Close(); }
        };
        _window.Resized += (sender, args) => {
            if (args.Width < AppConsts.AppMinWidth || args.Height < AppConsts.AppMinHeight)
            {
                _window.Size = new Vector2u(AppConsts.AppMinWidth, AppConsts.AppMinHeight);
            }
        };

        try
        {
            _font = new Font(AppConsts.FontPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Nie można załadować czcionki: {ex.Message}");
            Stop();
            return;
        }
        
        _timeTracker = new TimeTracker(_font, new Vector2f(1012, 10));

        InitializeMazeTable(_mazeTableRows, _mazeTableColumns, _mazeTableCellSize, AppConsts.SmallMazeFilename);
        InitializeButtons();

        _currentPathfinder = _bfsPathfinder;
    }

    private void StartMainLoop()
    {
        _clock = new Clock();
        _elapsedTime = 0.0f;

        while (_window.IsOpen)
        {
            Time deltaTime = _clock.Restart();
            _elapsedTime += deltaTime.AsSeconds();

            _window.DispatchEvents();

            Update(deltaTime);
            Draw();
        }
    }

    private void Update(Time deltaTime)
    {
        UpdateMousePosition();
        HandleMouseInput();
        AddMazeElements();

        _isAlgorithmRunning = _currentPathfinder.IsRunning;

        bool isSearching = _isAlgorithmRunning && !_currentPathfinder.IsExitFound;
        bool isDrawing = _isAlgorithmRunning && _currentPathfinder.IsExitFound;
        
        _timeTracker.Update(deltaTime, isSearching, isDrawing, _currentPathfinder.Steps);

        UpdatePathfindingAlgorithms();
    }

    private void Draw()
    {
        _window.Clear(AppConsts.BackgroundColor);

        DrawMazeTable();
        DrawButtons();
        DrawButtonsIllumination();
        DrawButtonSelection();

        _window.Draw(_timeTracker);

        _window.Display();
    }

    private void HandleMouseInput()
    {
        if (!Mouse.IsButtonPressed(Mouse.Button.Left)) return;

        foreach (var button in _buttons)
        {
            if (button.IsClicked(_mousePosition))
            {
                button.OnClick?.Invoke();
                return;
            }
        }
    }

    private void HandleStartButton()
    {
        if (_isAlgorithmRunning) return;
        _timeTracker.Reset();
        CopyMazeTable(_mazeTable, _mazeTableCopy);
        _currentPathfinder.Start();
    }

    private void HandleRestartButton()
    {
        _timeTracker.Reset();
        _currentPathfinder.Reset();
        _isAlgorithmRunning = false;
        CopyMazeTable(_mazeTableCopy, _mazeTable);
    }

    private void HandleSaveButton()
    {
        if (_isAlgorithmRunning) return;
        SaveMazeTable();
    }

    private void HandleGenerateButton()
    {
        if (_isAlgorithmRunning) return;
        _timeTracker.Reset();
        _dfsMazeGenerator.GenerateMaze(_mazeTable, _mazeTableRows, _mazeTableColumns, ref _startPoint, ref _endPoint);
    }

    private void SelectAlgorithm(IPathfinder pathfinder)
    {
        if (_isAlgorithmRunning) return;

        if (_currentPathfinder != pathfinder)
        {
            _timeTracker.Reset();
            _currentPathfinder.Reset();
            _currentPathfinder = pathfinder;
            CopyMazeTable(_mazeTableCopy, _mazeTable);
            _currentPathfinder.Reset();
        }
    }

    private void HandleSelectMaze(MazeSize newType, int rows, int columns, int cellSize, string filename)
    {
        if (_isAlgorithmRunning) return;
        if (_mazeSizeType != newType)
        {
            _timeTracker.Reset();
        }
        SelectMaze(_mazeSizeType, newType, rows, columns, cellSize, filename);
    }

    private void UpdatePathfindingAlgorithms()
    {
        if (_currentPathfinder.IsExitFound)
        {
            if (_elapsedTime >= AppConsts.PathfinderDrawingPathDelay.AsSeconds())
            {
                _currentPathfinder.DrawRoad(_mazeTable, _mazeTableRows, _mazeTableColumns, _startPoint);
                _elapsedTime = 0.0f;
            }
        }
        else if (_currentPathfinder.IsRunning)
        {
            if (_elapsedTime >= AppConsts.PathfinderCheckedCellsDelay.AsSeconds())
            {
                _currentPathfinder.FindRoad(_mazeTable, _mazeTableRows, _mazeTableColumns, _startPoint, _endPoint);
                _elapsedTime = 0.0f;
            }
        }
    }

    private void UpdateMousePosition()
    {
        Vector2i pixelPos = Mouse.GetPosition(_window);
        _mousePosition = _window.MapPixelToCoords(pixelPos);
    }

    private void InitializeMazeTable(int rows, int columns, int cellSize, string filename)
    {
        string[] lines = File.ReadAllLines(filename);
        int[][] tmp = lines.Select(line => line.Trim().Split(' ').Select(int.Parse).ToArray()).ToArray();

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                _mazeTable[i][j] = new MazeCell
                {
                    Position = new Vector2f(j * cellSize, i * cellSize),
                    Size = new Vector2f(cellSize, cellSize),
                    Id = (MazeCellType)tmp[i][j],
                    IsVisited = false,
                    IsChecked = false
                };

                switch (_mazeTable[i][j].Id)
                {
                    case MazeCellType.Path: _mazeTable[i][j].Color = AppConsts.MazeBackgroundColor; break;
                    case MazeCellType.Wall: _mazeTable[i][j].Color = AppConsts.MazeWallColor; break;
                    case MazeCellType.StartPoint:
                        _mazeTable[i][j].Color = AppConsts.StartPointColor;
                        _startPoint = new Vector2i(j, i);
                        break;
                    case MazeCellType.EndPoint:
                        _mazeTable[i][j].Color = AppConsts.EndPointColor;
                        _endPoint = new Vector2i(j, i);
                        break;
                }
            }
        }
        CopyMazeTable(_mazeTable, _mazeTableCopy);
    }

    private void CopyMazeTable(MazeCell[][] src, MazeCell[][] dst)
    {
        for (int i = 0; i < _mazeTableRows; i++)
        {
            for (int j = 0; j < _mazeTableColumns; j++)
            {
                dst[i][j] = new MazeCell(src[i][j]);
            }
        }
    }
    
    private void InitializeButtons()
    {
        _bfsButton = new Button(AppConsts.BfsButtonTexture, new Vector2f(400, 630), Color.White, new Vector2f(78, 50))
        { OnClick = () => SelectAlgorithm(_bfsPathfinder) };

        _dfsButton = new Button(AppConsts.DfsButtonTexture, new Vector2f(482, 630), Color.White, new Vector2f(78, 50))
        { OnClick = () => SelectAlgorithm(_dfsPathfinder) };

        _buttons = new List<Button>
        {
            new Button(AppConsts.StartButtonTexture, new Vector2f(100, 630), Color.White, new Vector2f(100, 50))
                { OnClick = HandleStartButton },
            new Button(AppConsts.RestartButtonTexture, new Vector2f(250, 630), Color.White, new Vector2f(100, 50))
                { OnClick = HandleRestartButton },

            new Button(AppConsts.WallButtonTexture, new Vector2f(1100, 200), Color.White, new Vector2f(72, 72))
                { OnClick = () => { if (!_isAlgorithmRunning) _mode = EditMode.PutWall; } },
            new Button(AppConsts.StartPointButtonTexture, new Vector2f(1100, 300), Color.White, new Vector2f(72, 72))
                { OnClick = () => { if (!_isAlgorithmRunning) _mode = EditMode.PutStartPoint; } },
            new Button(AppConsts.EndPointButtonTexture, new Vector2f(1100, 400), Color.White, new Vector2f(72, 72))
                { OnClick = () => { if (!_isAlgorithmRunning) _mode = EditMode.PutEndPoint; } },

            new Button(AppConsts.SaveButtonTexture, new Vector2f(1100, 500), Color.White, new Vector2f(72, 72))
                { OnClick = HandleSaveButton },

            _bfsButton,
            _dfsButton,

            new Button(AppConsts.MazeSmallButtonTexture, new Vector2f(1012, 100), Color.White, new Vector2f(50, 50))
                { OnClick = () => HandleSelectMaze(MazeSize.Small, AppConsts.SmallMazeRows, AppConsts.SmallMazeColumns, AppConsts.SmallMazeCellSize, AppConsts.SmallMazeFilename) },
            new Button(AppConsts.MazeMediumButtonTexture, new Vector2f(1112, 100), Color.White, new Vector2f(50, 50))
                { OnClick = () => HandleSelectMaze(MazeSize.Medium, AppConsts.MediumMazeRows, AppConsts.MediumMazeColumns, AppConsts.MediumMazeCellSize, AppConsts.MediumMazeFilename) },
            new Button(AppConsts.MazeBigButtonTexture, new Vector2f(1212, 100), Color.White, new Vector2f(50, 50))
                { OnClick = () => HandleSelectMaze(MazeSize.Big, AppConsts.BigMazeRows, AppConsts.BigMazeColumns, AppConsts.BigMazeCellSize, AppConsts.BigMazeFilename) },

            new Button(AppConsts.GenerateButtonTexture, new Vector2f(600, 630), Color.White, new Vector2f(100, 50))
                { OnClick = HandleGenerateButton }
        };
    }

    private void DrawButtons()
    {
        foreach (var button in _buttons) _window.Draw(button);
    }

    private void DrawButtonsIllumination()
    {
        foreach (var button in _buttons)
        {
            if (button.GetGlobalBounds().Contains(_mousePosition.X, _mousePosition.Y))
            {
                _buttonIllumination.Size = button.Size;
                _buttonIllumination.Position = button.Position;
                _window.Draw(_buttonIllumination);
                return;
            }
        }
    }

    private void DrawButtonSelection()
    {
        var selectedButton = (_currentPathfinder == _bfsPathfinder) ? _bfsButton : _dfsButton;

        _buttonSelection.Size = selectedButton.Size;
        _buttonSelection.Position = selectedButton.Position;
        _window.Draw(_buttonSelection);
    }
    
    private void AddMazeElements()
    {
        var bounds = new FloatRect(AppConsts.MazeAreaX, AppConsts.MazeAreaY, _mazeAreaWidth, _mazeAreaHeight);
        if (!bounds.Contains(_mousePosition.X, _mousePosition.Y) || _isAlgorithmRunning)
        {
            return;
        }

        if (!Mouse.IsButtonPressed(Mouse.Button.Left) && !Mouse.IsButtonPressed(Mouse.Button.Right))
        {
            return;
        }

        int i = (int)(_mousePosition.Y / _mazeTableCellSize);
        int j = (int)(_mousePosition.X / _mazeTableCellSize);

        if (i < _mazeTableRows && j < _mazeTableColumns)
        {
            if (Mouse.IsButtonPressed(Mouse.Button.Left))
            {
                switch (_mode)
                {
                    case EditMode.PutWall:
                        _mazeTable[i][j].Id = MazeCellType.Wall;
                        _mazeTable[i][j].Color = AppConsts.MazeWallColor;
                        break;
                    case EditMode.PutEndPoint:
                        RemovePoint(MazeCellType.EndPoint);
                        _mazeTable[i][j].Id = MazeCellType.EndPoint;
                        _mazeTable[i][j].Color = AppConsts.EndPointColor;
                        _endPoint = new Vector2i(j, i);
                        break;
                    case EditMode.PutStartPoint:
                        RemovePoint(MazeCellType.StartPoint);
                        _mazeTable[i][j].Id = MazeCellType.StartPoint;
                        _mazeTable[i][j].Color = AppConsts.StartPointColor;
                        _startPoint = new Vector2i(j, i);
                        break;
                }
            }
            else if (Mouse.IsButtonPressed(Mouse.Button.Right))
            {
                _mazeTable[i][j].Id = MazeCellType.Path;
                _mazeTable[i][j].Color = AppConsts.MazeBackgroundColor;
            }
        }
    }

    private void RemovePoint(MazeCellType pointId)
    {
        Vector2i pointToClear;
        if (pointId == MazeCellType.StartPoint)
        {
            pointToClear = _startPoint;
            _startPoint = new Vector2i(-1, -1);
        }
        else if (pointId == MazeCellType.EndPoint)
        {
            pointToClear = _endPoint;
            _endPoint = new Vector2i(-1, -1);
        }
        else
        {
            return;
        }

        if (pointToClear.Y >= 0 && pointToClear.X >= 0 &&
            pointToClear.Y < _mazeTableRows && pointToClear.X < _mazeTableColumns)
        {
            var oldCell = _mazeTable[pointToClear.Y][pointToClear.X];
            if (oldCell.Id == pointId)
            {
                oldCell.Id = MazeCellType.Path;
                oldCell.Color = AppConsts.MazeBackgroundColor;
            }
        }
    }

    private void DrawMazeTable()
    {
        for (int i = 0; i < _mazeTableRows; i++)
        {
            for (int j = 0; j < _mazeTableColumns; j++)
            {
                _window.Draw(_mazeTable[i][j]);
            }
        }
    }

    private void SaveMazeTable()
    {
        string filename = "";
        switch (_mazeSizeType)
        {
            case MazeSize.Small: filename = AppConsts.SmallMazeFilename; break;
            case MazeSize.Medium: filename = AppConsts.MediumMazeFilename; break;
            case MazeSize.Big: filename = AppConsts.BigMazeFilename; break;
        }

        var sb = new StringBuilder();
        for (int i = 0; i < _mazeTableRows; i++)
        {
            for (int j = 0; j < _mazeTableColumns; j++)
            {
                sb.Append((int)_mazeTable[i][j].Id + " ");
            }
            sb.AppendLine();
        }
        File.WriteAllText(filename, sb.ToString());
    }

    private void SelectMaze(MazeSize oldType, MazeSize newType, int rows, int columns, int cellSize, string filename)
    {
        if (oldType == newType) return;

        SetMazeParameters(newType, rows, columns, cellSize);

        _mazeTable = ArrayRepository.CreateTwoDimArray<MazeCell>(rows, columns);
        _mazeTableCopy = ArrayRepository.CreateTwoDimArray<MazeCell>(rows, columns);

        InitializeMazeTable(rows, columns, cellSize, filename);
    }

    private void SetMazeParameters(MazeSize size, int rows, int columns, int cellSize)
    {
        _mazeSizeType = size;
        _mazeTableRows = rows;
        _mazeTableColumns = columns;
        _mazeTableCellSize = cellSize;

        _mazeAreaWidth = columns * cellSize;
        _mazeAreaHeight = rows * cellSize;
    }
}