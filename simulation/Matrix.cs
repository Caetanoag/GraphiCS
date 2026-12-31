using Microsoft.VisualBasic;

public class Matrix<T>
{
    private readonly T[,] _elements;

    public int Rows { get; }
    public int Columns { get; }

    public Matrix(int rows, int columns)
    {
        Rows = rows;
        Columns = columns;
        _elements = new T[rows, columns];
    }

    internal T GetAt(int row, int column) => _elements[row, column];
    internal void SetAt(int row, int column, T value) => _elements[row, column] = value;
}