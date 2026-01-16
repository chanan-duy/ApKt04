using System.Diagnostics;
using System.Text;

namespace ApKt04;

public static class Logic
{
	public static async Task RunLogic()
	{
		var matrixA = new Matrix(1000, 200);
		var matrixB = new Matrix(200, 1000);

		FillMatrixWithRandom(matrixA);
		FillMatrixWithRandom(matrixB);

		Console.WriteLine("Matrix A:");
		// PrintOutMatrix(matrixA);
		Console.WriteLine("too big");

		Console.Write(Environment.NewLine);

		Console.WriteLine("Matrix B:");
		// PrintOutMatrix(matrixB);
		Console.WriteLine("too big");

		Console.Write(Environment.NewLine);
		Console.WriteLine("Multiplying them (via multiple tasks in parallel)...");

		await RunMultiplyTest(matrixA, matrixB, true);

		Console.Write(Environment.NewLine);
		Console.WriteLine("Running sequentially now:");

		await RunMultiplyTest(matrixA, matrixB, false);
	}

	private static async Task RunMultiplyTest(Matrix matrixA, Matrix matrixB, bool inParallel)
	{
		var taskMulFirst = Task.Run(() =>
		{
			var stopwatch = Stopwatch.StartNew();
			var multResult = MultiplyMatrix(matrixA, matrixB);
			stopwatch.Stop();

			// Console.WriteLine("Matrix Multiply Result of A & B:");
			// PrintOutMatrix(multResult);

			Console.WriteLine($"Multiplying (simple) took: {stopwatch.ElapsedMilliseconds:N0}ms");
		});
		var taskMulSecond = Task.Run(() =>
		{
			var stopwatch = Stopwatch.StartNew();
			var multResult2 = MultiplyMatrixParallelFor(matrixA, matrixB);
			stopwatch.Stop();
			Console.WriteLine($"Multiplying (Parallel For) took: {stopwatch.ElapsedMilliseconds:N0}ms");
		});
		var taskMulThird = Task.Run(() =>
		{
			var stopwatch = Stopwatch.StartNew();
			var multResult3 = MultiplyMatrixDoubleParallelFor(matrixA, matrixB);
			stopwatch.Stop();
			Console.WriteLine($"Multiplying (Double Parallel For) took: {stopwatch.ElapsedMilliseconds:N0}ms");
		});

		Task[] tasks = [taskMulFirst, taskMulSecond, taskMulThird];

		var stopwatch = Stopwatch.StartNew();
		if (inParallel)
		{
			await Task.WhenAll(tasks);
		}
		else
		{
			foreach (var task in tasks)
			{
				await task;
			}
		}

		stopwatch.Stop();
		Console.WriteLine($"Took in total: {stopwatch.ElapsedMilliseconds:N0}ms");
	}

	private static Matrix MultiplyMatrix(Matrix a, Matrix b)
	{
		var result = new Matrix(a.Rows, b.Columns);

		for (var i = 0; i < result.Rows; i++)
		{
			for (var j = 0; j < result.Columns; j++)
			{
				for (var k = 0; k < a.Columns; k++)
				{
					result.Data[i, j] += a.Data[i, k] * b.Data[k, j];
				}
			}
		}

		return result;
	}

	private static Matrix MultiplyMatrixParallelFor(Matrix a, Matrix b)
	{
		var result = new Matrix(a.Rows, b.Columns);

		Parallel.For(0, result.Rows, i =>
		{
			for (var j = 0; j < result.Columns; j++)
			{
				for (var k = 0; k < a.Columns; k++)
				{
					result.Data[i, j] += a.Data[i, k] * b.Data[k, j];
				}
			}
		});

		return result;
	}

	private static Matrix MultiplyMatrixDoubleParallelFor(Matrix a, Matrix b)
	{
		var result = new Matrix(a.Rows, b.Columns);

		Parallel.For(0, result.Rows, i =>
		{
			// I know, just for testing...
			Parallel.For(0, result.Columns, j =>
			{
				for (var k = 0; k < a.Columns; k++)
				{
					result.Data[i, j] += a.Data[i, k] * b.Data[k, j];
				}
			});
		});

		return result;
	}


	private static void FillMatrixWithRandom(Matrix matrix)
	{
		var data = matrix.Data;

		for (var i = 0; i < matrix.Rows; i++)
		{
			for (var j = 0; j < matrix.Columns; j++)
			{
				var num = Random.Shared.Next(1, 40);
				data[i, j] = num;
			}
		}
	}

	private static readonly StringBuilder Builder = new();

	private static void PrintOutMatrix(Matrix matrix)
	{
		if (matrix.Rows == 0 || matrix.Columns == 0)
		{
			return;
		}

		Builder.Clear();

		var data = matrix.Data;

		for (var i = 0; i < matrix.Rows; i++)
		{
			for (var j = 0; j < matrix.Columns; j++)
			{
				var num = data[i, j];
				Builder.Append($"{num,2} ");
			}

			Builder.Append(Environment.NewLine);
		}

		var stringToPrint = Builder.ToString();
		Builder.Clear();
		Console.Write(stringToPrint);
	}
}
