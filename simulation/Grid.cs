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
}