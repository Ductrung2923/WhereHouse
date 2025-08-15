using System;
using System.Globalization;

class Program
{

	static void Main()
	{

		try
		{

			Console.WriteLine("nhap a:");
			int a = int.Parse(Console.ReadLine());
			Console.WriteLine("nhap b:");
			int b = int.Parse(Console.ReadLine());


			int result = a / b;

			Console.WriteLine(result);
		}
		catch (FormatException ex)
		{
			Console.WriteLine("loi dinh dang");
		}
		catch (DivideByZeroException ex)
		{
			Console.WriteLine("loi chia 0");
		}

	} 


	}

