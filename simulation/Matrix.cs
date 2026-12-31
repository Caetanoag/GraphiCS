using Microsoft.VisualBasic;

public class Matrix<T>
{
    private readonly T[,] _inside;

    public int Rows { get; }
    public int Columns { get; }

    public Matrix(int rows, int columns)
    {
        Rows = rows;
        Columns = columns;
        _inside = new T[rows, columns];
    }

    internal T GetAt(int row, int column) => _inside[row, column];
    internal void SetAt(int row, int column, T value) => _inside[row, column] = value;
}