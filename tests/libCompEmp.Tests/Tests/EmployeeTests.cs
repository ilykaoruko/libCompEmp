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
    public void AddEmployee_ByCopyOfCompany_UsesStoredCompany()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        var copy = new Company("Копия", company.Id);

        var employee = scope.Repository.AddEmployee("Анна", copy);

        Assert.NotNull(employee);
        Assert.Same(company, employee.Company);
        Assert.Same(employee, Assert.Single(company.Employees));
        Assert.Empty(copy.Employees);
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

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(42)]
    public void AddEmployee_WithoutMatchingCompany_ReturnsNull(int id)
    {
        using var scope = new TestScope();
        var existing = scope.Factory.CreateCompany("Компания");
        var missing = new Company("Отсутствует", id);

        var byId = scope.Repository.AddEmployee("Иван", id);
        var byCompany = scope.Repository.AddEmployee("Иван", missing);

        Assert.Null(byId);
        Assert.Null(byCompany);
        Assert.Empty(existing.Employees);
        Assert.Empty(missing.Employees);
    }

    [Fact]
    public void AddEmployee_NullCompany_ReturnsNull()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");

        var result = scope.Repository.AddEmployee("Иван", null!);

        Assert.Null(result);
        Assert.Empty(company.Employees);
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
    public void GetEmployees_EmptyNullAndUnknownCompany_ReturnEmptySequence()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");

        var empty = scope.Repository.GetEmployees(company);
        var missing = scope.Repository.GetEmployees(new Company("Другая", 42));
        var noCompany = scope.Repository.GetEmployees(null!);

        Assert.Empty(empty);
        Assert.Empty(missing);
        Assert.Empty(noCompany);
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

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, -1)]
    [InlineData(42, 1)]
    [InlineData(1, 42)]
    public void GetEmployee_InvalidOrMissingId_ReturnsNull(int employeeId, int companyId)
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        scope.Factory.CreateEmployee("Иван", company);

        var employee = scope.Repository.GetEmployee(employeeId, companyId);

        Assert.Null(employee);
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
    public void UpdateEmployee_MissingEmployeeOrCompany_ReturnsNull()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        var employee = scope.Factory.CreateEmployee("Иван", company)!;
        var otherCompany = new Company("Другая", 42);

        var missingEmployee = scope.Repository.UpdateEmployee(new Employee("Анна", 42, company), company);
        var missingCompany = scope.Repository.UpdateEmployee(employee, otherCompany);

        Assert.Null(missingEmployee);
        Assert.Null(missingCompany);
        Assert.Equal("Иван", employee.Name);
    }

    [Fact]
    public void UpdateEmployee_NullEmployeeOrCompany_Throws()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        var employee = scope.Factory.CreateEmployee("Иван", company)!;

        var employeeError = Record.Exception(() => scope.Repository.UpdateEmployee(null!, company));
        var companyError = Record.Exception(() => scope.Repository.UpdateEmployee(employee, null!));

        Assert.IsType<ArgumentNullException>(employeeError);
        Assert.IsType<ArgumentNullException>(companyError);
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

    [Fact]
    public void RemoveEmployee_MissingOrNullArguments_LeaveExistingEmployee()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        var employee = scope.Factory.CreateEmployee("Иван", company)!;

        scope.Repository.RemoveEmployee(new Employee("Анна", 42, company), company);
        scope.Repository.RemoveEmployee(employee, new Company("Другая", 42));
        scope.Repository.RemoveEmployee(null!, company);
        scope.Repository.RemoveEmployee(employee, null!);

        Assert.Same(employee, Assert.Single(company.Employees));
    }

    [Fact]
    public void AddEmployees_ReplacesContentsAndSynchronizesLinks()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        var old = scope.Factory.CreateEmployee("Иван", company)!;
        var first = new Employee("Анна", 2, company.Id);
        var second = new Employee("Ольга", 5, 42);

        var count = scope.Repository.AddEmployees([first, second], company);

        Assert.Equal(2, count);
        Assert.Equal(new[] { first, second }, company.Employees);
        Assert.Null(old.Company);
        Assert.All(company.Employees, employee => Assert.Same(company, employee.Company));
        Assert.All(company.Employees, employee => Assert.Equal(company.Id, employee.CompanyId));
        Assert.Equal(6, scope.Factory.CreateEmployee("Виктор", company)!.Id);
    }

    [Fact]
    public void AddEmployees_WhenGivenExistingList_PreservesAllEmployees()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        var employee = scope.Factory.CreateEmployee("Иван", company)!;

        var count = scope.Repository.AddEmployees(company.Employees, company);

        Assert.Equal(1, count);
        Assert.Same(employee, Assert.Single(company.Employees));
        Assert.Same(company, employee.Company);
    }

    [Fact]
    public void AddEmployees_EmptyList_ClearsAndRestartsEmployeeIds()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        var first = scope.Factory.CreateEmployee("Иван", company)!;

        var count = scope.Repository.AddEmployees([], company);

        Assert.Equal(0, count);
        Assert.Empty(company.Employees);
        Assert.Null(first.Company);
        Assert.Equal(1, scope.Factory.CreateEmployee("Анна", company)!.Id);
    }

    [Fact]
    public void AddEmployees_InvalidArguments_ThrowAndPreserveContents()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        var employee = scope.Factory.CreateEmployee("Иван", company)!;

        var nullList = Record.Exception(() => scope.Repository.AddEmployees(null!, company));
        var nullCompany = Record.Exception(() => scope.Repository.AddEmployees([], null!));
        var missingCompany = Record.Exception(() => scope.Repository.AddEmployees([], new Company("Другая", 42)));

        Assert.IsType<ArgumentNullException>(nullList);
        Assert.IsType<ArgumentNullException>(nullCompany);
        Assert.IsType<ArgumentException>(missingCompany);
        Assert.Same(employee, Assert.Single(company.Employees));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t")]
    public void InvalidEmployeeName_IsRejectedBeforeMutation(string? name)
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        var employee = scope.Factory.CreateEmployee("Иван", company)!;

        var constructorById = Record.Exception(() => new Employee(name!, 42, company.Id));
        var constructorByCompany = Record.Exception(() => new Employee(name!, 42, company));
        var setterError = Record.Exception(() => employee.Name = name!);
        var addById = scope.Repository.AddEmployee(name!, company.Id);
        var addByCompany = scope.Repository.AddEmployee(name!, company);

        Assert.IsType<ArgumentException>(constructorById);
        Assert.IsType<ArgumentException>(constructorByCompany);
        Assert.IsType<ArgumentException>(setterError);
        Assert.Null(addById);
        Assert.Null(addByCompany);
        Assert.Equal("Иван", employee.Name);
        Assert.Same(employee, Assert.Single(company.Employees));
    }

    [Fact]
    public void EmployeeConstructor_ById_StoresIdWithNullCompany()
    {
        const int companyId = 42;

        var employee = new Employee("Иван", 7, companyId);

        Assert.Equal(7, employee.Id);
        Assert.Equal("Иван", employee.Name);
        Assert.Equal(companyId, employee.CompanyId);
        Assert.Null(employee.Company);
    }

    [Fact]
    public void EmployeeConstructor_NullCompany_Throws()
    {
        var error = Record.Exception(() => new Employee("Иван", 1, null!));

        Assert.IsType<ArgumentNullException>(error);
    }

    [Fact]
    public void CreateEmployee_IdOverflow_DoesNotAddEmployee()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        var existing = new Employee("Иван", int.MaxValue, company);
        scope.Repository.AddEmployees([existing], company);

        var error = Record.Exception(() => scope.Factory.CreateEmployee("Анна", company));

        Assert.IsType<OverflowException>(error);
        Assert.Same(existing, Assert.Single(company.Employees));
    }
}
