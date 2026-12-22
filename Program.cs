using System;
using System.Globalization;

namespace LR6_K2S1_T2
{
	internal class Program
	{
		static void Main(string[] args)
		{
			CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
			CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
			Console.WriteLine("непрямокутний зубчастий");
			double[][] badJagged = new double[][]
			{
				new double[] { 1, 2, 3 },
				new double[] { 4, 5 }
            };

			MyMatrix autoFixedMatrix;
			try
			{
				autoFixedMatrix = new MyMatrix(badJagged);
			}
			catch (InvalidMatrixDimensionsException ex)
			{
				Console.WriteLine($"{ex.Message}");
				Console.WriteLine("виправлення:домальовуємо нулики у короткі рядки");

				int maxCols = 0;
				foreach (var row in badJagged)
					{
					     if (row.Length > maxCols)
					     { 
					     maxCols = row.Length;
					     }
					}

				double[][] fixedJagged = new double[badJagged.Length][];
				for (int i = 0; i < badJagged.Length; i++)
				{
					fixedJagged[i] = new double[maxCols];
					Array.Copy(badJagged[i], fixedJagged[i], badJagged[i].Length);
				}

				autoFixedMatrix = new MyMatrix(fixedJagged);
			}

			Console.WriteLine("Виправлена матриця:");
			Console.WriteLine(autoFixedMatrix);

			Console.WriteLine("введення матриці");
			MyMatrix userMatrix = null;
			while (userMatrix == null)
			{
				try
				{
					Console.WriteLine("матрицю в один рядок (щоб перейти на наступний рядок треба ';')");
					userMatrix = new MyMatrix(Console.ReadLine().Replace(";", "\n"));
				}
				catch (MatrixParseException ex)
				{
					Console.WriteLine($"{ex.Message} ще раз-формат кал\n");
				}
				catch (InvalidMatrixDimensionsException ex)
				{
					Console.WriteLine($"{ex.Message} розміри кал,ще раз пишіть\n");
				}
			}

			Console.WriteLine("матриця:");
			Console.WriteLine(userMatrix);

			Console.WriteLine("Перевірка детермінанта (понт ієрархією винятків):");
			try
			{
				Console.WriteLine($"Детермінант матриці = {userMatrix.CalcDeterminant()}");
			}
			catch (NonSquareMatrixException ex)
			{
				Console.WriteLine($"виняток: {ex.Message} (Перевірено: {ex.Rows} != {ex.Columns})");
			}
			catch (MatrixException ex)
			{
				Console.WriteLine($"помилка матриці: {ex.Message}");
			}
		}
	}
}