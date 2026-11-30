namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed;

    public CEFactory(Repository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repo = repository;
    }

    public Company CreateCompany(string companyName)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var companies = _repo.Context.Companies;
        var id = checked(companies.Select(company => company.Id).DefaultIfEmpty().Max() + 1);
        var company = new Company(companyName, id);
        companies.Add(company);
        return company;
    }

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var company = _repo.GetCompany(companyId);
        if (company is null || string.IsNullOrWhiteSpace(employeeName))
            return null;

        var employees = company.Employees;
        var id = checked(employees.Select(employee => employee.Id).DefaultIfEmpty().Max() + 1);
        var employee = new Employee(employeeName, id, company);
        employees.Add(employee);
        return employee;
    }

    public Employee? CreateEmployee(string employeeName, Company company) =>
        CreateEmployee(employeeName, company?.Id ?? 0);

    public void Dispose()
    {
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
