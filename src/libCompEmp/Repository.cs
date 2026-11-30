namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;

    public ApplicationContext Context { get; }

    public Repository(ApplicationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        Context = context;
    }

    public void FactoryRegistration(CEFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        _factory = factory;
    }

    public Company? AddCompany(string companyName) => _factory?.CreateCompany(companyName);

    public int AddCompanies(List<Company> companieslist)
    {
        ArgumentNullException.ThrowIfNull(companieslist);

        var retainedCompanies = companieslist.ToHashSet(ReferenceEqualityComparer.Instance);
        foreach (var company in Context.Companies)
        {
            if (!retainedCompanies.Contains(company))
                DetachEmployees(company);
        }

        Context.Companies.Clear();
        foreach (var company in companieslist)
            Context.Companies.Add(company);

        return companieslist.Count;
    }

    public Company? UpdateCompany(Company company)
    {
        ArgumentNullException.ThrowIfNull(company);
        ArgumentException.ThrowIfNullOrWhiteSpace(company.Name);

        var current = GetCompany(company.Id);
        if (current is not null)
            current.Name = company.Name;

        return current;
    }

    public void RemoveCompany(Company company)
    {
        var current = GetCompany(company?.Id ?? 0);
        if (current is null)
            return;

        DetachEmployees(current);
        Context.Companies.Remove(current);
    }

    public IEnumerable<Company> GetCompanies() => Context.Companies.ToArray();

    public Company? GetCompany(int id) => id <= 0
        ? null
        : Context.Companies.FirstOrDefault(company => company.Id == id);

    public Employee? AddEmployee(string employeeName, Company company) =>
        _factory?.CreateEmployee(employeeName, company);

    public Employee? AddEmployee(string employeeName, int companyId) =>
        _factory?.CreateEmployee(employeeName, companyId);

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        ArgumentNullException.ThrowIfNull(emplist);
        ArgumentNullException.ThrowIfNull(company);

        var current = GetCompany(company.Id)
            ?? throw new ArgumentException("Компания отсутствует в контексте.", nameof(company));

        // Входной список может совпадать с коллекцией компании.
        var replacements = emplist.ToArray();
        DetachEmployees(current);
        foreach (var employee in replacements)
        {
            employee.CompanyId = current.Id;
            employee.Company = current;
            current.Employees.Add(employee);
        }

        return replacements.Length;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(company);

        var current = GetEmployee(employee.Id, company.Id);
        if (current is not null)
            current.Name = employee.Name;

        return current;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        if (employee is null || company is null)
            return;

        var current = GetCompany(company.Id);
        var employeeToRemove = current?.Employees.FirstOrDefault(item => item.Id == employee.Id);
        if (current is null || employeeToRemove is null)
            return;

        current.Employees.Remove(employeeToRemove);
        employeeToRemove.Company = null;
    }

    public IEnumerable<Employee> GetEmployees(Company company) =>
        GetCompany(company?.Id ?? 0)?.Employees.ToArray() ?? [];

    public Employee? GetEmployee(int employeeId, int companyId)
    {
        if (employeeId <= 0 || companyId <= 0)
            return null;

        return GetCompany(companyId)?.Employees.FirstOrDefault(employee => employee.Id == employeeId);
    }

    private static void DetachEmployees(Company company)
    {
        foreach (var employee in company.Employees)
            employee.Company = null;

        company.Employees.Clear();
    }
}
