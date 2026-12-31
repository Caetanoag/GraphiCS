using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace GraphiCS.Simulation;

public class Grid<T>
{
    private readonly T[,] _elements;

    public int Rows { get; }
    public int Columns { get; }

    public Grid(int rows, int columns)
    {
        if (rows <= 0) throw new ArgumentOutOfRangeException(nameof(rows));
        if (columns <= 0) throw new ArgumentOutOfRangeException(nameof(columns));

        Rows = rows;
        Columns = columns;
        _elements = new T[rows, columns];
    }
    private void VerifyBounds(int row, int column)
    {
        if (row < 0 || row >= Rows)
            throw new ArgumentOutOfRangeException(nameof(row), $"row must be in [0, {Rows - 1}]");
        if (column < 0 || column >= Columns)
            throw new ArgumentOutOfRangeException(nameof(column), $"column must be in [0, {Columns - 1}]");
    }

    public T this[int row, int column]
    {
        get { VerifyBounds(row, column); return _elements[row, column]; }
        set { VerifyBounds(row, column); _elements[row, column] = value; }
    }

    public int Inject(int row, int column, int radius, T value)
    {
        int injected = 0;
        for (int r = row - radius; r <= row + radius; r++)
        {
            for (int c = column - radius; c <= column + radius; c++)
            {
                if (c < 0 || c >= Columns || r < 0 || r > Rows)
                    continue;

                Vector2 distanceV = new(c - column, r - row);
                if (distanceV.LengthSquared() > radius * radius)
                    continue;
                this[r, c] = value;
                injected++;
            }
        }
        return injected;
    }
}