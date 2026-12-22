using System;

namespace LR6_K2S1_T2
{
	public partial class MyMatrix
	{
		private double? _cachedDeterminant = null;

		partial void InvalidateDeterminantCache()
		{
			_cachedDeterminant = null;
		}

		public static MyMatrix operator +(MyMatrix a, MyMatrix b)
		{
			if (a == null || b == null)
				throw new MatrixException("Одна з матриць null.");

			if (a.Height != b.Height || a.Width != b.Width)
				throw new InvalidMatrixDimensionsException($"Неможливо додати матриці  {a.Height}x{a.Width} і {b.Height}x{b.Width}.");

			double[,] result = new double[a.Height, a.Width];
			for (int i = 0; i < a.Height; i++)
			{
				for (int j = 0; j < a.Width; j++)
				{
					result[i, j] = a._data[i, j] + b._data[i, j];
				}
			}
			return new MyMatrix(result);
		}

		public static MyMatrix operator *(MyMatrix a, MyMatrix b)
		{
			if (a == null || b == null)
				throw new MatrixException("Одна з матриць null.");

			if (a.Width != b.Height)
				throw new InvalidMatrixDimensionsException($"не можна множити матриці розміром {a.Height}x{a.Width} та {b.Height}x{b.Width}.");

			double[,] result = new double[a.Height, b.Width];
			for (int i = 0; i < a.Height; i++)
			{
				for (int j = 0; j < b.Width; j++)
				{
					double sum = 0;
					for (int k = 0; k < a.Width; k++)
					{
						sum += a._data[i, k] * b._data[k, j];
					}
					result[i, j] = sum;
				}
			}
			return new MyMatrix(result);
		}

		protected double[,] GetTransponedArray()
		{
			double[,] transponed = new double[Width, Height];
			for (int i = 0; i < Height; i++)
			{
				for (int j = 0; j < Width; j++)
				{
					transponed[j, i] = _data[i, j];
				}
			}
			return transponed;
		}

		public MyMatrix GetTransponedCopy()
		{
			return new MyMatrix(GetTransponedArray());
		}

		public void TransponeMe()
		{
			_data = GetTransponedArray();
			InvalidateDeterminantCache();
		}

		public double CalcDeterminant()
		{
			if (Height != Width)
				throw new NonSquareMatrixException(Height, Width);

			if (_cachedDeterminant.HasValue)
				return _cachedDeterminant.Value;

			int n = Height;
			double[,] temp = (double[,])_data.Clone();
			double det = 1.0;

			for (int i = 0; i < n; i++)
			{
				int pivot = i;
				for (int j = i + 1; j < n; j++)
				{
					if (Math.Abs(temp[j, i]) > Math.Abs(temp[pivot, i]))
						pivot = j;
				}

				if (Math.Abs(temp[pivot, i]) < 1e-12)
				{
					_cachedDeterminant = 0.0;
					return 0.0;
				}

				if (pivot != i)
				{
					for (int k = i; k < n; k++)
					{
						double swap = temp[i, k];
						temp[i, k] = temp[pivot, k];
						temp[pivot, k] = swap;
					}
					det = -det;
				}

				det *= temp[i, i];

				for (int j = i + 1; j < n; j++)
				{
					double factor = temp[j, i] / temp[i, i];
					for (int k = i + 1; k < n; k++)
					{
						temp[j, k] -= factor * temp[i, k];
					}
				}
			}

			_cachedDeterminant = det;
			return det;
		}

		public double[] SolveCramer(double[] b)
		{
			if (Height != Width)
				throw new NonSquareMatrixException(Height, Width);

			if (b == null || b.Length != Height)
				throw new InvalidMatrixDimensionsException($"довжина вектора вільних членів ({b?.Length ?? 0}) має дорівнювати розміру матриці ({Height}).");

			double mainDet = CalcDeterminant();
			if (Math.Abs(mainDet) < 1e-12)
				throw new MatrixException("Система не має єдиного розв'язку (детермінант=0).");

			int n = Height;
			double[] result = new double[n];

			for (int col = 0; col < n; col++)
			{
				double[,] temp = (double[,])_data.Clone();
				for (int row = 0; row < n; row++)
				{
					temp[row, col] = b[row];
				}
				MyMatrix tempMatrix = new MyMatrix(temp);
				result[col] = tempMatrix.CalcDeterminant() / mainDet;
			}

			return result;
		}
	}
}