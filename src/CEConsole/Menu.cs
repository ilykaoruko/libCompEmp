using libCompEmp;

namespace CEConsole;

internal sealed class Menu(IRepository repository)
{
    private const string MenuPrompt = "Выберите пункт: ";

    public void Run()
    {
        try
        {
            RunMainMenu();
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine();
            ViewUtils.PrintMessage("Ввод завершён. Приложение закрыто.");
        }
    }

    private void RunMainMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
            Console.WriteLine("""
                1. Управление компаниями
                2. Управление сотрудниками
                3. Просмотр данных
                4. Очистка всех данных
                5. Выход
                """);

            switch (ConsoleInput.ReadInt(MenuPrompt))
            {
                case 1: RunCompanyMenu(); break;
                case 2: RunEmployeeMenu(); break;
                case 3: ShowData(); break;
                case 4: ClearData(); break;
                case 5: ViewUtils.PrintMessage("Работа завершена."); return;
                default: ViewUtils.PrintError("Выберите пункт от 1 до 5."); break;
            }
        }
    }

    private void RunCompanyMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            Console.WriteLine("""
                1. Добавить компанию
                2. Показать список компаний
                3. Обновить компанию
                4. Удалить компанию
                5. Назад
                """);

            switch (ConsoleInput.ReadInt(MenuPrompt))
            {
                case 1: AddCompany(); break;
                case 2: ShowCompanies(); break;
                case 3: UpdateCompany(); break;
                case 4: RemoveCompany(); break;
                case 5: return;
                default: ViewUtils.PrintError("Выберите пункт от 1 до 5."); break;
            }
        }
    }

    private void RunEmployeeMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            Console.WriteLine("""
                1. Добавить сотрудника
                2. Показать сотрудников
                3. Обновить сотрудника
                4. Удалить сотрудника
                5. Назад
                """);

            switch (ConsoleInput.ReadInt(MenuPrompt))
            {
                case 1: AddEmployee(); break;
                case 2: ShowEmployees(); break;
                case 3: UpdateEmployee(); break;
                case 4: RemoveEmployee(); break;
                case 5: return;
                default: ViewUtils.PrintError("Выберите пункт от 1 до 5."); break;
            }
        }
    }

    private void AddCompany()
    {
        var name = ReadName("Название компании: ");
        if (name is null)
            return;

        var company = repository.AddCompany(name);
        if (company is not null)
            ViewUtils.PrintMessage($"Компания «{company.Name}» добавлена (ID: {company.Id}).");
        else
            ViewUtils.PrintError("Не удалось добавить компанию.");
    }

    private void ShowCompanies()
    {
        ViewUtils.PrintHeader("Список компаний");
        var companies = repository.GetCompanies().ToList();
        ViewUtils.PrintMessage($"Всего компаний: {companies.Count}");
        foreach (var company in companies)
            ViewUtils.PrintCompanyInfo(company);
    }

    private void UpdateCompany()
    {
        var company = ReadCompany();
        if (company is null)
            return;

        var name = ReadName("Новое название: ");
        if (name is null)
            return;

        repository.UpdateCompany(new Company(name, company.Id));
        ViewUtils.PrintMessage($"Название компании обновлено (ID: {company.Id}).");
    }

    private void RemoveCompany()
    {
        var company = ReadCompany();
        if (company is null)
            return;

        if (!ConfirmAction($"Удалить компанию «{company.Name}» и её сотрудников? (да/нет): "))
            return;

        repository.RemoveCompany(company);
        ViewUtils.PrintMessage("Компания и её сотрудники удалены.");
    }

    private void AddEmployee()
    {
        var company = ReadCompany();
        if (company is null)
            return;

        var name = ReadName("Имя сотрудника: ");
        if (name is null)
            return;

        var employee = repository.AddEmployee(name, company.Id);
        if (employee is not null)
            ViewUtils.PrintMessage($"Сотрудник «{employee.Name}» добавлен (ID: {employee.Id}).");
        else
            ViewUtils.PrintError("Не удалось добавить сотрудника.");
    }

    private void ShowEmployees()
    {
        var company = ReadCompany();
        if (company is null)
            return;

        ViewUtils.PrintHeader($"Сотрудники компании «{company.Name}»");
        PrintEmployees(company);
    }

    private void UpdateEmployee()
    {
        var company = ReadCompany();
        if (company is null)
            return;

        var employee = ReadEmployee(company);
        if (employee is null)
            return;

        var name = ReadName("Новое имя: ");
        if (name is null)
            return;

        repository.UpdateEmployee(new Employee(name, employee.Id, company.Id), company);
        ViewUtils.PrintMessage($"Имя сотрудника обновлено (ID: {employee.Id}).");
    }

    private void RemoveEmployee()
    {
        var company = ReadCompany();
        if (company is null)
            return;

        var employee = ReadEmployee(company);
        if (employee is null || !ConfirmAction($"Удалить сотрудника «{employee.Name}»? (да/нет): "))
            return;

        repository.RemoveEmployee(employee, company);
        ViewUtils.PrintMessage("Сотрудник удалён.");
    }

    private void ShowData()
    {
        ViewUtils.PrintHeader("Просмотр данных");
        var companies = repository.GetCompanies().ToList();
        ViewUtils.PrintMessage($"Всего компаний: {companies.Count}");
        foreach (var company in companies)
        {
            ViewUtils.PrintCompanyInfo(company);
            PrintEmployees(company);
        }
    }

    private void PrintEmployees(Company company)
    {
        var employees = repository.GetEmployees(company).ToList();
        if (employees.Count == 0)
            ViewUtils.PrintMessage("   Пока нет сотрудников.");

        foreach (var employee in employees)
            ViewUtils.PrintEmployeeInfo(employee);
    }

    private void ClearData()
    {
        if (!ConfirmAction("Очистить все данные? (да/нет): "))
            return;

        repository.AddCompanies([]);
        ViewUtils.PrintMessage("Все данные очищены.");
    }

    private Company? ReadCompany()
    {
        var id = ConsoleInput.ReadInt("ID компании: ");
        var company = repository.GetCompany(id);
        if (company is null)
            ViewUtils.PrintError(id <= 0 ? "ID компании должен быть положительным." : "Компания не найдена.");

        return company;
    }

    private Employee? ReadEmployee(Company company)
    {
        var id = ConsoleInput.ReadInt("ID сотрудника: ");
        var employee = repository.GetEmployee(id, company.Id);
        if (employee is null)
            ViewUtils.PrintError(id <= 0 ? "ID сотрудника должен быть положительным." : "Сотрудник не найден.");

        return employee;
    }

    private static string? ReadName(string prompt)
    {
        var name = ConsoleInput.ReadString(prompt);
        if (!string.IsNullOrWhiteSpace(name))
            return name;

        ViewUtils.PrintError("Введите непустое название или имя.");
        return null;
    }

    private static bool ConfirmAction(string prompt)
    {
        var confirmed = ConsoleInput.Confirm(prompt);
        if (!confirmed)
            ViewUtils.PrintMessage("Действие отменено.");

        return confirmed;
    }
}
