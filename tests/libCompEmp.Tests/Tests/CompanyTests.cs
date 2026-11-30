namespace libCompEmp.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        using var scope = new TestScope(registerFactory: false);

        var result = scope.Repository.AddCompany("Тест");

        Assert.Null(result);
        Assert.Empty(scope.Context.Companies);
    }

    [Fact]
    public void AddCompany_WithFactory_StoresCompanyWithIdOne()
    {
        using var scope = new TestScope();

        var company = scope.Repository.AddCompany("Тест");

        Assert.NotNull(company);
        Assert.Equal(1, company.Id);
        Assert.Equal("Тест", company.Name);
        Assert.Same(company, Assert.Single(scope.Context.Companies));
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void CreateCompany_ThreeCalls_AssignsSequentialIds()
    {
        using var scope = new TestScope();

        var companies = new[] { "Первая", "Вторая", "Третья" }.Select(scope.Factory.CreateCompany).ToArray();

        Assert.Equal(new[] { 1, 2, 3 }, companies.Select(company => company.Id));
        Assert.Equal(companies, scope.Context.Companies);
    }

    [Fact]
    public void CreateCompany_AfterRemoval_UsesCurrentMaximum()
    {
        using var scope = new TestScope();
        var first = scope.Factory.CreateCompany("Первая");
        var second = scope.Factory.CreateCompany("Вторая");
        scope.Repository.RemoveCompany(second);

        var replacement = scope.Factory.CreateCompany("Новая");

        Assert.Equal(first.Id + 1, replacement.Id);
    }

    [Fact]
    public void GetCompanies_ReturnsSnapshotOfAllCompanies()
    {
        using var scope = new TestScope();
        var first = scope.Factory.CreateCompany("Первая");
        var second = scope.Factory.CreateCompany("Вторая");

        var companies = scope.Repository.GetCompanies();
        scope.Factory.CreateCompany("Третья");

        Assert.Collection(companies, company => Assert.Same(first, company), company => Assert.Same(second, company));
    }

    [Fact]
    public void GetCompany_ExistingId_ReturnsStoredInstance()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Тест");

        var result = scope.Repository.GetCompany(company.Id);

        Assert.Same(company, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(42)]
    public void GetCompany_InvalidOrMissingId_ReturnsNull(int id)
    {
        using var scope = new TestScope();
        scope.Factory.CreateCompany("Тест");

        var result = scope.Repository.GetCompany(id);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany_ChangesNameAndPreservesIdentityAndEmployees()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Старое имя");
        var employee = scope.Factory.CreateEmployee("Иван", company)!;
        var update = new Company("Новое имя", company.Id);

        var result = scope.Repository.UpdateCompany(update);

        Assert.Same(company, result);
        Assert.Equal(update.Id, company.Id);
        Assert.Equal("Новое имя", company.Name);
        Assert.Same(employee, Assert.Single(company.Employees));
        Assert.Same(company, employee.Company);
    }

    [Fact]
    public void UpdateCompany_MissingId_ReturnsNull()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Тест");

        var result = scope.Repository.UpdateCompany(new Company("Другое имя", company.Id + 1));

        Assert.Null(result);
        Assert.Equal("Тест", company.Name);
    }

    [Fact]
    public void UpdateCompany_Null_Throws()
    {
        using var scope = new TestScope();

        var error = Record.Exception(() => scope.Repository.UpdateCompany(null!));

        Assert.IsType<ArgumentNullException>(error);
    }

    [Fact]
    public void RemoveCompany_RemovesStoredInstanceAndDetachesEmployees()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Тест");
        var employee = scope.Factory.CreateEmployee("Иван", company)!;

        scope.Repository.RemoveCompany(new Company("Копия", company.Id));

        Assert.Empty(scope.Context.Companies);
        Assert.Empty(company.Employees);
        Assert.Null(employee.Company);
        Assert.Null(scope.Repository.GetCompany(company.Id));
    }

    [Fact]
    public void RemoveCompany_NullAndMissingId_LeaveContextUnchanged()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Тест");

        scope.Repository.RemoveCompany(null!);
        scope.Repository.RemoveCompany(new Company("Другая", company.Id + 1));

        Assert.Same(company, Assert.Single(scope.Context.Companies));
    }

    [Fact]
    public void AddCompanies_ReplacesContentsAndPreservesRetainedCompanies()
    {
        using var scope = new TestScope();
        var removed = scope.Factory.CreateCompany("Старая");
        var removedEmployee = scope.Factory.CreateEmployee("Анна", removed)!;
        var retained = scope.Factory.CreateCompany("Остаётся");
        var retainedEmployee = scope.Factory.CreateEmployee("Иван", retained)!;
        var added = new Company("Новая", 10);

        var count = scope.Repository.AddCompanies([retained, added]);

        Assert.Equal(2, count);
        Assert.Equal(new[] { retained, added }, scope.Context.Companies);
        Assert.Empty(removed.Employees);
        Assert.Null(removedEmployee.Company);
        Assert.Same(retained, retainedEmployee.Company);
        Assert.Equal(11, scope.Factory.CreateCompany("Следующая").Id);
    }

    [Fact]
    public void AddCompanies_EmptyList_ClearsContextAndRestartsIds()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Тест");
        var employee = scope.Factory.CreateEmployee("Анна", company)!;

        var count = scope.Repository.AddCompanies([]);

        Assert.Equal(0, count);
        Assert.Empty(scope.Context.Companies);
        Assert.Null(employee.Company);
        Assert.Equal(1, scope.Factory.CreateCompany("Новая").Id);
    }

    [Fact]
    public void AddCompanies_Null_ThrowsAndKeepsExistingCompanies()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Тест");

        var error = Record.Exception(() => scope.Repository.AddCompanies(null!));

        Assert.IsType<ArgumentNullException>(error);
        Assert.Same(company, Assert.Single(scope.Context.Companies));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t")]
    public void InvalidCompanyName_IsRejectedBeforeMutation(string? name)
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Тест");

        var createError = Record.Exception(() => new Company(name!, 42));
        var setterError = Record.Exception(() => company.Name = name!);
        var addError = Record.Exception(() => scope.Repository.AddCompany(name!));

        Assert.IsType<ArgumentException>(createError);
        Assert.IsType<ArgumentException>(setterError);
        Assert.IsType<ArgumentException>(addError);
        Assert.Equal("Тест", company.Name);
        Assert.Same(company, Assert.Single(scope.Context.Companies));
    }

    [Fact]
    public void CreateCompany_IdOverflow_DoesNotAddCompany()
    {
        using var scope = new TestScope();
        var company = new Company("Тест", int.MaxValue);
        scope.Repository.AddCompanies([company]);

        var error = Record.Exception(() => scope.Factory.CreateCompany("Новая"));

        Assert.IsType<OverflowException>(error);
        Assert.Same(company, Assert.Single(scope.Context.Companies));
    }
}
