namespace ApKt04;

public class Matrix
{
	public int[,] Data { get; }
	public int Rows => Data.GetLength(0);
	public int Columns => Data.GetLength(1);

	public Matrix(int rows, int columns)
	{
		Data = new int[rows, columns];
	}
}
