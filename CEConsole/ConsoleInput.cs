namespace CEConsole;

public static class ConsoleInput
{
	public static int ReadInt(string prompt)
	{
		while (true)
		{
			Console.Write(prompt);
			if (int.TryParse(Console.ReadLine(), out var result))
				return result;

			Console.WriteLine("Введите корректное число.");
		}
	}

	public static string? ReadString(string prompt)
	{
		Console.Write(prompt);
		var input = Console.ReadLine()?.Trim();
		return string.IsNullOrWhiteSpace(input) ? null : input;
	}

	public static bool Confirm(string prompt = "Подтвердите действие (y/n): ")
	{
		while (true)
		{
			Console.Write(prompt);
			var input = Console.ReadLine()?.Trim().ToLower();

			if (input == "y" || input == "yes" || input == "да" || input == "д")
				return true;

			if (input == "n" || input == "no" || input == "нет" || input == "н")
				return false;

			Console.WriteLine("Введите 'y' для да или 'n' для нет.");
		}
	}
}