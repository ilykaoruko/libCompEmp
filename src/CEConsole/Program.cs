using System.Text;

namespace CEConsole;

internal static class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        using var app = new AppContextInitializer();
        new Menu(app.Repository).Run();
    }
}
