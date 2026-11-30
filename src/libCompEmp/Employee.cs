namespace libCompEmp;

public class Employee
{
    private string _name;

    public int Id { get; private set; }

    public string Name
    {
        get => _name;
        set => _name = ValidateName(value);
    }

    public int CompanyId { get; set; }
    public Company? Company { get; set; }

    public Employee(string name, int id, int companyId)
    {
        _name = ValidateName(name);
        Id = id;
        CompanyId = companyId;
    }

    public Employee(string name, int id, Company company)
        : this(name, id, GetCompanyId(company))
    {
        Company = company;
    }

    private static int GetCompanyId(Company company)
    {
        ArgumentNullException.ThrowIfNull(company);
        return company.Id;
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя сотрудника должно быть непустым.", nameof(name));

        return name;
    }
}
