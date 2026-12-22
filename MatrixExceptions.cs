using System;

namespace LR6_K2S1_T2
{
	//самий перший базовий виняток для всього
	public class MatrixException : Exception
	{
		public MatrixException() : base("Сталася помилка під час роботи з матрицею.") { }
		public MatrixException(string message) : base(message) { }
		public MatrixException(string message, Exception innerException) : base(message, innerException) { }
	}

	//його синуля для неправильних розмірів
	public class InvalidMatrixDimensionsException : MatrixException
	{
		public InvalidMatrixDimensionsException() : base("Некоректні або несумісні розміри матриці.") { }
		public InvalidMatrixDimensionsException(string message) : base(message) { }
		public InvalidMatrixDimensionsException(string message, Exception innerException) : base(message, innerException) { }
	}

	//його внук що каже що матриця неквадратна
	public class NonSquareMatrixException : InvalidMatrixDimensionsException
	{
		public int Rows { get; }
		public int Columns { get; }

		public NonSquareMatrixException(int rows, int columns)
			: base($"Матриця має бути квадратною, але її розмір: {rows}x{columns}.")
		{
			Rows = rows;
			Columns = columns;
		}

		public NonSquareMatrixException(string message) : base(message) { }
	}

	//нелюбимий син який вказує на неправильний парс
	public class MatrixParseException : MatrixException
	{
		public string InvalidValue { get; }

		public MatrixParseException(string message, string invalidValue = ""): base(message)
		{
			InvalidValue = invalidValue;
		}

		public MatrixParseException(string message, Exception innerException) : base(message, innerException) { }
	}
}