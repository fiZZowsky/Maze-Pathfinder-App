using SFML.Graphics;
using SFML.System;

public static class AppConsts
{
    // Window settings
    public const int AppWidth = 1280;
    public const int AppHeight = 720;
    public const string AppTitle = "Maze!";
    public const int AppMinWidth = 800;
    public const int AppMinHeight = 450;

    // Small Maze
    public const int SmallMazeRows = 15;
    public const int SmallMazeColumns = 24;
    public const int SmallMazeCellSize = 40;
    public const string SmallMazeFilename = "SavedMaze/small_maze.txt";

    // Medium Maze
    public const int MediumMazeRows = 20;
    public const int MediumMazeColumns = 32;
    public const int MediumMazeCellSize = 30;
    public const string MediumMazeFilename = "SavedMaze/medium_maze.txt";

    // Big Maze
    public const int BigMazeRows = 30;
    public const int BigMazeColumns = 48;
    public const int BigMazeCellSize = 20;
    public const string BigMazeFilename = "SavedMaze/big_maze.txt";

    // Maze Area
    public const int MazeAreaX = 0;
    public const int MazeAreaY = 0;

    // Colors
    public static readonly Color EndPointColor = new Color(232, 65, 24);
    public static readonly Color StartPointColor = new Color(76, 209, 55);
    public static readonly Color BackgroundColor = new Color(45, 52, 54);
    public static readonly Color MazeBackgroundColor = new Color(240, 240, 240);
    public static readonly Color MazeWallColor = new Color(25, 25, 25);
    public static readonly Color MazeTrackColor = new Color(75, 192, 222);
    public static readonly Color MazeVisitedCellColor = new Color(0, 184, 148);

    // Delays
    public static readonly Time PathfinderCheckedCellsDelay = Time.FromSeconds(0.01f);
    public static readonly Time PathfinderDrawingPathDelay = Time.FromSeconds(0.1f);

    // Textures
    public const string StartButtonTexture = "Resources/Textures/start.png";
    public const string RestartButtonTexture = "Resources/Textures/restart.png";
    public const string WallButtonTexture = "Resources/Textures/boxwhite.png";
    public const string StartPointButtonTexture = "Resources/Textures/boxgreen.png";
    public const string EndPointButtonTexture = "Resources/Textures/boxred.png";
    public const string SaveButtonTexture = "Resources/Textures/save.png";
    public const string BfsButtonTexture = "Resources/Textures/BFS_BTN.png";
    public const string DfsButtonTexture = "Resources/Textures/DFS_BTN.png";
    public const string MazeSmallButtonTexture = "Resources/Textures/1x.png";
    public const string MazeMediumButtonTexture = "Resources/Textures/2x.png";
    public const string MazeBigButtonTexture = "Resources/Textures/4x.png";
    public const string GenerateButtonTexture = "Resources/Textures/generate.png";

    // Fonts
    public const string FontPath = "Resources/Fonts/Roboto-Regular.ttf";
}