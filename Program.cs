using System.Text;

internal static class Program
{
    private static void Main()
    {
        bool playAgain = true;

        while (playAgain)
        {
            var game = new Game();
            playAgain = game.Run();
        }
    }
}

internal sealed class Piece
{
    public Piece(int[,] shape, int row, int col)
    {
        Shape = shape;
        Row = row;
        Col = col;
    }

    public int[,] Shape { get; }
    public int Row { get; set; }
    public int Col { get; set; }

    public Piece RotateClockwise()
    {
        int rows = Shape.GetLength(0);
        int cols = Shape.GetLength(1);
        var rotated = new int[cols, rows];

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                rotated[col, rows - 1 - row] = Shape[row, col];
            }
        }

        return new Piece(rotated, Row, Col);
    }
}

internal sealed class Board
{
    private readonly Random random = new();
    private int[,] cells;
    private Piece? activePiece;

    public Board(int rows, int cols)
    {
        Rows = rows;
        Cols = cols;
        cells = new int[rows, cols];
    }

    public int Rows { get; }
    public int Cols { get; }
    public int Score { get; private set; }

    public bool SpawnPiece()
    {
        var shape = GetRandomShape();
        int startCol = (Cols - shape.GetLength(1)) / 2;

        if (!CanPlace(shape, 0, startCol))
        {
            activePiece = null;
            return false;
        }

        activePiece = new Piece(shape, 0, startCol);
        DrawActivePiece();
        return true;
    }

    public bool Tick()
    {
        if (activePiece is null)
        {
            return false;
        }

        if (TryMove(1, 0))
        {
            return true;
        }

        LockPiece();
        return false;
    }

    public bool TryMove(int deltaRow, int deltaCol)
    {
        if (activePiece is null)
        {
            return false;
        }

        ClearActivePiece();
        int newRow = activePiece.Row + deltaRow;
        int newCol = activePiece.Col + deltaCol;

        if (CanPlace(activePiece.Shape, newRow, newCol))
        {
            activePiece.Row = newRow;
            activePiece.Col = newCol;
            DrawActivePiece();
            return true;
        }

        DrawActivePiece();
        return false;
    }

    public bool TryRotate()
    {
        if (activePiece is null)
        {
            return false;
        }

        Piece original = activePiece;
        Piece rotated = original.RotateClockwise();
        ClearActivePiece();

        if (CanPlace(rotated.Shape, rotated.Row, rotated.Col))
        {
            activePiece = rotated;
            DrawActivePiece();
            return true;
        }

        activePiece = original;
        DrawActivePiece();
        return false;
    }

    public string Render()
    {
        var builder = new StringBuilder();
        builder.Append('┌');
        builder.Append('─', 2 * Cols + 1);
        builder.AppendLine("┐");

        for (int row = 0; row < Rows; row++)
        {
            builder.Append('│');
            for (int col = 0; col < Cols; col++)
            {
                builder.Append(cells[row, col] == 1 ? '■' : '·');
                builder.Append(' ');
            }

            builder.AppendLine("│");
        }

        builder.Append('└');
        builder.Append('─', 2 * Cols + 1);
        builder.AppendLine("┘");
        builder.AppendLine($"Score: {Score}");
        return builder.ToString();
    }

    public bool IsGameOver()
    {
        return activePiece is null && !CanPlace(GetRandomShape(), 0, (Cols - 4) / 2);
    }

    private void LockPiece()
    {
        if (activePiece is null)
        {
            return;
        }

        DrawActivePiece();
        ClearFullRows();
        activePiece = null;
    }

    private void ClearActivePiece()
    {
        if (activePiece is null)
        {
            return;
        }

        for (int row = 0; row < activePiece.Shape.GetLength(0); row++)
        {
            for (int col = 0; col < activePiece.Shape.GetLength(1); col++)
            {
                if (activePiece.Shape[row, col] == 1)
                {
                    int boardRow = activePiece.Row + row;
                    int boardCol = activePiece.Col + col;
                    if (boardRow >= 0 && boardRow < Rows && boardCol >= 0 && boardCol < Cols)
                    {
                        cells[boardRow, boardCol] = 0;
                    }
                }
            }
        }
    }

    private void DrawActivePiece()
    {
        if (activePiece is null)
        {
            return;
        }

        for (int row = 0; row < activePiece.Shape.GetLength(0); row++)
        {
            for (int col = 0; col < activePiece.Shape.GetLength(1); col++)
            {
                if (activePiece.Shape[row, col] == 1)
                {
                    int boardRow = activePiece.Row + row;
                    int boardCol = activePiece.Col + col;
                    if (boardRow >= 0 && boardRow < Rows && boardCol >= 0 && boardCol < Cols)
                    {
                        cells[boardRow, boardCol] = 1;
                    }
                }
            }
        }
    }

    private bool CanPlace(int[,] shape, int row, int col)
    {
        for (int shapeRow = 0; shapeRow < shape.GetLength(0); shapeRow++)
        {
            for (int shapeCol = 0; shapeCol < shape.GetLength(1); shapeCol++)
            {
                if (shape[shapeRow, shapeCol] != 1)
                {
                    continue;
                }

                int boardRow = row + shapeRow;
                int boardCol = col + shapeCol;

                if (boardRow < 0 || boardRow >= Rows || boardCol < 0 || boardCol >= Cols)
                {
                    return false;
                }

                if (cells[boardRow, boardCol] == 1)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private void ClearFullRows()
    {
        var nextRows = new int[Rows, Cols];
        int targetRow = Rows - 1;

        for (int row = Rows - 1; row >= 0; row--)
        {
            bool isFull = true;
            for (int col = 0; col < Cols; col++)
            {
                if (cells[row, col] == 0)
                {
                    isFull = false;
                    break;
                }
            }

            if (!isFull)
            {
                for (int col = 0; col < Cols; col++)
                {
                    nextRows[targetRow, col] = cells[row, col];
                }
                targetRow--;
            }
            else
            {
                Score += 100;
            }
        }

        cells = nextRows;
    }

    private int[,] GetRandomShape()
    {
        int shapeIndex = random.Next(0, 7);
        return shapeIndex switch
        {
            0 => new[,] { { 1, 1, 1, 1 } },
            1 => new[,] { { 1, 1 }, { 1, 1 } },
            2 => new[,] { { 0, 1, 0 }, { 1, 1, 1 } },
            3 => new[,] { { 0, 1, 1 }, { 1, 1, 0 } },
            4 => new[,] { { 1, 1, 0 }, { 0, 1, 1 } },
            5 => new[,] { { 1, 0, 0 }, { 1, 1, 1 } },
            _ => new[,] { { 0, 0, 1 }, { 1, 1, 1 } },
        };
    }
}

internal sealed class Game
{
    private readonly Board board = new(20, 10);

    public bool Run()
    {
        Console.CursorVisible = false;

        if (!board.SpawnPiece())
        {
            ShowGameOver();
            return PromptRestart();
        }

        while (true)
        {
            Console.Clear();
            Console.Write(board.Render());
            Console.WriteLine("Controls: ← → move, ↑ rotate, ↓ soft drop, Q quit");

            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                switch (key.Key)
                {
                    case ConsoleKey.LeftArrow:
                        board.TryMove(0, -1);
                        break;
                    case ConsoleKey.RightArrow:
                        board.TryMove(0, 1);
                        break;
                    case ConsoleKey.UpArrow:
                        board.TryRotate();
                        break;
                    case ConsoleKey.DownArrow:
                        board.TryMove(1, 0);
                        break;
                    case ConsoleKey.Q:
                        Console.WriteLine("Goodbye!");
                        return false;
                }
            }

            if (!board.Tick())
            {
                if (!board.SpawnPiece())
                {
                    ShowGameOver();
                    return PromptRestart();
                }
            }

            Thread.Sleep(250);
        }
    }

    private static void ShowGameOver()
    {
        Console.Clear();
        Console.WriteLine("Game Over!");
        Console.WriteLine("Press Y to play again or N to quit.");
    }

    private static bool PromptRestart()
    {
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Y)
            {
                return true;
            }

            if (key.Key == ConsoleKey.N || key.Key == ConsoleKey.Q)
            {
                return false;
            }
        }
    }
}
