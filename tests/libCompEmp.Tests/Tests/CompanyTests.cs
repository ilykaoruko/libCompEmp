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

    [Fact]
    public void GetCompany_InvalidOrMissingId_ReturnsNull()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Тест");

        var invalidIds = new[] { 0, -1, company.Id + 1 };
        var results = invalidIds.Select(scope.Repository.GetCompany).ToArray();

        Assert.All(results, result => Assert.Null(result));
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
}
