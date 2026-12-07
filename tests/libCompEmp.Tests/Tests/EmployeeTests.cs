namespace libCompEmp.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_BothOverloadsWithoutFactory_ReturnNull()
    {
        using var scope = new TestScope(registerFactory: false);
        var company = new Company("Компания", 1);
        scope.Repository.AddCompanies([company]);

        var byCompany = scope.Repository.AddEmployee("Иван", company);
        var byId = scope.Repository.AddEmployee("Иван", company.Id);

        Assert.Null(byCompany);
        Assert.Null(byId);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompany_StoresEmployeeWithBothCompanyLinks()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");

        var employee = scope.Repository.AddEmployee("Иван", company);

        Assert.NotNull(employee);
        Assert.Equal(1, employee.Id);
        Assert.Equal("Иван", employee.Name);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Same(company, employee.Company);
        Assert.Same(employee, Assert.Single(company.Employees));
    }

    [Fact]
    public void AddEmployee_ByCompanyId_StoresEmployeeInContext()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");

        var employee = scope.Repository.AddEmployee("Петров", company.Id);

        Assert.NotNull(employee);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Same(company, employee.Company);
        Assert.Same(employee, Assert.Single(company.Employees));
    }

    [Fact]
    public void AddEmployee_AssignsIdsSeparatelyInEachCompany()
    {
        using var scope = new TestScope();
        var firstCompany = scope.Factory.CreateCompany("Первая");
        var secondCompany = scope.Factory.CreateCompany("Вторая");

        var first = scope.Repository.AddEmployee("Иван", firstCompany)!;
        var second = scope.Repository.AddEmployee("Анна", firstCompany)!;
        var third = scope.Repository.AddEmployee("Ольга", secondCompany)!;

        Assert.Equal(new[] { 1, 2 }, firstCompany.Employees.Select(employee => employee.Id));
        Assert.Equal(first.Id, third.Id);
        Assert.Equal(2, second.Id);
        Assert.Same(first, scope.Repository.GetEmployee(first.Id, firstCompany.Id));
        Assert.Same(third, scope.Repository.GetEmployee(first.Id, secondCompany.Id));
    }

    [Fact]
    public void GetEmployees_ReturnsSnapshotFromRequestedCompany()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        var other = scope.Factory.CreateCompany("Другая компания");
        var first = scope.Factory.CreateEmployee("Иван", company)!;
        var second = scope.Factory.CreateEmployee("Анна", company)!;
        scope.Factory.CreateEmployee("Ольга", other);

        var employees = scope.Repository.GetEmployees(company);
        scope.Factory.CreateEmployee("Виктор", company);

        Assert.Collection(employees, employee => Assert.Same(first, employee), employee => Assert.Same(second, employee));
    }

    [Fact]
    public void GetEmployee_ByTwoIds_ReturnsStoredEmployee()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        var employee = scope.Factory.CreateEmployee("Иван", company)!;

        var result = scope.Repository.GetEmployee(employee.Id, company.Id);

        Assert.Same(employee, result);
    }

    [Fact]
    public void GetEmployee_InvalidOrMissingId_ReturnsNull()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        var employee = scope.Factory.CreateEmployee("Иван", company)!;

        var invalidIds = new[]
        {
            (0, company.Id),
            (employee.Id, 0),
            (-1, -1),
            (employee.Id + 1, company.Id),
            (employee.Id, company.Id + 1),
        };
        var results = invalidIds.Select(ids => scope.Repository.GetEmployee(ids.Item1, ids.Item2)).ToArray();

        Assert.All(results, result => Assert.Null(result));
    }

    [Fact]
    public void UpdateEmployee_ChangesNameAndPreservesIdentityAndCompany()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        var employee = scope.Factory.CreateEmployee("Иван", company)!;
        var update = new Employee("Виктор", employee.Id, 99);

        var result = scope.Repository.UpdateEmployee(update, company);

        Assert.Same(employee, result);
        Assert.Equal(update.Id, employee.Id);
        Assert.Equal("Виктор", employee.Name);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Same(company, employee.Company);
    }

    [Fact]
    public void RemoveEmployee_RemovesAndDetachesOnlyEmployeeInRequestedCompany()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        var otherCompany = scope.Factory.CreateCompany("Другая");
        var employee = scope.Factory.CreateEmployee("Иван", company)!;
        var otherEmployee = scope.Factory.CreateEmployee("Анна", otherCompany)!;

        scope.Repository.RemoveEmployee(new Employee("Копия", employee.Id, company.Id), company);

        Assert.Empty(company.Employees);
        Assert.Null(employee.Company);
        Assert.Null(scope.Repository.GetEmployee(employee.Id, company.Id));
        Assert.Same(otherEmployee, Assert.Single(otherCompany.Employees));
    }
}
