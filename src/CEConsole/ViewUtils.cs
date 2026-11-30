using libCompEmp;

namespace CEConsole;

internal static class ViewUtils
{
    public static void PrintHeader(string title)
    {
        Console.WriteLine();
        PrintSeparator();
        Console.WriteLine(title);
        PrintSeparator();
    }

    public static void PrintCompanyInfo(Company company) =>
        Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");

    public static void PrintEmployeeInfo(Employee employee) =>
        Console.WriteLine($"   [ID: {employee.Id}] {employee.Name} (ID компании: {employee.CompanyId})");

    public static void PrintSeparator() =>
        Console.WriteLine("════════════════════════════════════════════════════");

    public static void PrintMessage(string message) => Console.WriteLine(message);

    public static void PrintError(string message) => Console.WriteLine($"Ошибка. {message}");
}
