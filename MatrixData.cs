using System;
using System.Globalization;
using System.Text;

namespace LR6_K2S1_T2
{
	public partial class MyMatrix
	{
		private double[,] _data;

		public int Height => _data.GetLength(0);
		public int Width => _data.GetLength(1);

		public int getHeight() => Height;
		public int getWidth() => Width;

		public double this[int row, int col]
		{
			get
			{
				if (row < 0 || row >= Height || col < 0 || col >= Width)
					throw new IndexOutOfRangeException($"Індекс [{row}, {col}] виходить за межі матриці {Height}x{Width}.");
				return _data[row, col];
			}
			set
			{
				if (row < 0 || row >= Height || col < 0 || col >= Width)
					throw new IndexOutOfRangeException($"Індекс [{row}, {col}] виходить за межі матриці {Height}x{Width}.");
				_data[row, col] = value;
				InvalidateDeterminantCache();
			}
		}

		public double getElement(int row, int col) => this[row, col];
		public void setElement(int row, int col, double value) => this[row, col] = value;

		public MyMatrix(MyMatrix other)
		{
			if (other == null)
				throw new MatrixException("Неможливо скопіювати null-матрицю.");

			_data = (double[,])other._data.Clone();
		}

		public MyMatrix(double[,] arr)
		{
			if (arr == null || arr.GetLength(0) == 0 || arr.GetLength(1) == 0)
				throw new InvalidMatrixDimensionsException("масив порожній або null.");

			_data = (double[,])arr.Clone();
		}

		public MyMatrix(double[][] jagged)
		{
			if (jagged == null || jagged.Length == 0 || jagged[0] == null || jagged[0].Length == 0)
				throw new InvalidMatrixDimensionsException("масив порожній або null.");

			int rows = jagged.Length;
			int cols = jagged[0].Length;

			_data = new double[rows, cols];

			for (int i = 0; i < rows; i++)
			{
				if (jagged[i] == null)
					throw new InvalidMatrixDimensionsException($"Рядок {i} дорівнює null.");

				if (jagged[i].Length != cols)
					throw new InvalidMatrixDimensionsException($"Рядок {i} довжиною {jagged[i].Length}, а я хотів {cols}. Матриця не є прямокутною і вопще мені не нравиться.");

				for (int j = 0; j < cols; j++)
				{
					_data[i, j] = jagged[i][j];
				}
			}
		}

		public MyMatrix(string[] lines)
		{
			if (lines == null || lines.Length == 0)
				{ 
				throw new InvalidMatrixDimensionsException("Масив рядків порожній або null.");
				}

			int rows = lines.Length;
			int cols = -1;

			double[,] temp = null;

			for (int i = 0; i < rows; i++)
			{
				if (string.IsNullOrWhiteSpace(lines[i]))
					{ 
					throw new MatrixParseException($"Рядок {i} порожній...або null"); 
					}

				string[] parts = lines[i].Split(new char[] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);

				if (cols == -1)
				{
					cols = parts.Length;
					temp = new double[rows, cols];
				}
				else if (parts.Length != cols)
				{
					throw new InvalidMatrixDimensionsException($"Різна кількість елементів у рядку {i}: хочу {cols}, а там {parts.Length}.");
				}

				for (int j = 0; j < cols; j++)
				{
					if (!double.TryParse(parts[j], NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
					{
						throw new MatrixParseException($"Не виходить зробити з '{parts[j]}' число.", parts[j]);
					}
					temp[i, j] = val;
				}
			}

			_data = temp;
		}

		public MyMatrix(string text): this(SplitTextToLines(text))
		{
		}

		private static string[] SplitTextToLines(string text)
		{
			if (string.IsNullOrWhiteSpace(text))
				throw new MatrixParseException("рядок для створення матриці пустий");

			return text.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		}

		public override string ToString()
		{
			var sb = new StringBuilder();
			for (int i = 0; i < Height; i++)
			{
				for (int j = 0; j < Width; j++)
				{
					sb.Append(_data[i, j].ToString(CultureInfo.InvariantCulture));
					if (j < Width - 1)
						sb.Append('\t');
				}
				if (i < Height - 1)
					sb.AppendLine();
			}
			return sb.ToString();
		}

		partial void InvalidateDeterminantCache();
	}
}