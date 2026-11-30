namespace CEConsole;

internal static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine() ?? throw new EndOfStreamException();
            if (int.TryParse(input, out var number))
                return number;

            ViewUtils.PrintError("Введите целое число.");
        }
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim();
    }

    public static bool Confirm(string prompt = "Подтвердите действие (да/нет): ")
    {
        while (true)
        {
            switch (ReadString(prompt)?.ToLowerInvariant())
            {
                case "y" or "yes" or "да" or "д":
                    return true;
                case "n" or "no" or "нет" or "н" or null:
                    return false;
                default:
                    ViewUtils.PrintError("Введите да или нет (д/н, y/n, yes/no).");
                    break;
            }
        }
    }
}
