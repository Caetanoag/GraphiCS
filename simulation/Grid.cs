namespace GraphiCS.Simulation;

public class Grid<T>
{
    private readonly T[] _elements;

    public int Rows { get; }
    public int Columns { get; }

    public Grid(int rows, int columns)
    {
        if (rows <= 0) throw new ArgumentOutOfRangeException(nameof(rows));
        if (columns <= 0) throw new ArgumentOutOfRangeException(nameof(columns));

        Rows = rows;
        Columns = columns;
        _elements = new T[checked(rows * columns)];
    }
    private void VerifyBounds(int row, int column)
    {
        if (row < 0 || row >= Rows)
            throw new ArgumentOutOfRangeException(nameof(row), $"row must be in [0, {Rows - 1}]");
        if (column < 0 || column >= Columns)
            throw new ArgumentOutOfRangeException(nameof(column), $"column must be in [0, {Columns - 1}]");
    }
    public bool IsInBounds(int row, int column)
    {
        return row >= 0 && row < Rows &&
           column >= 0 && column < Columns;
    }
    public T this[int row, int column]
    {
        get { VerifyBounds(row, column); return _elements[row * Columns + column]; }
        set { VerifyBounds(row, column); _elements[row * Columns + column] = value; }
    }

    public int Fill(T value)
    {
        Array.Fill(_elements, value);
        return _elements.Length;
    }
    public int FillCircle(int row, int column, int radius, T value)
    {
        if (radius < 0)
            throw new ArgumentOutOfRangeException(nameof(radius));
        int injected = 0;
        int r2 = radius * radius;
        for (int r = row - radius; r <= row + radius; r++)
        {
            if (r < 0 || r >= Rows)
                continue;
            for (int c = column - radius; c <= column + radius; c++)
            {
                if (c < 0 || c >= Columns)
                    continue;

                int dr = r - row, dc = c - column;
                if (dr * dr + dc * dc > r2)
                    continue;
                this[r, c] = value;
                injected++;
            }
        }
        return injected;
    }
}