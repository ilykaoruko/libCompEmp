namespace libCompEmp;

public class Company
{
    private string _name;

    public int Id { get; private set; }

    public string Name
    {
        get => _name;
        set => _name = ValidateName(value);
    }

    public List<Employee> Employees { get; set; } = new();

    public Company(string name, int id)
    {
        _name = ValidateName(name);
        Id = id;
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название компании должно быть непустым.", nameof(name));

        return name;
    }
}
