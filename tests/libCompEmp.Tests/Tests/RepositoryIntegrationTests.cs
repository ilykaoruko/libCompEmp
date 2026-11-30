using System.Text.Json;

namespace libCompEmp.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void RepositoryAndFactory_ShareContextAndPreserveCompanyBoundaries()
    {
        using var scope = new TestScope();
        IRepository repository = scope.Repository;

        var first = repository.AddCompany("ТехПроф")!;
        var second = repository.AddCompany("СофтСтудия")!;
        var ivan = repository.AddEmployee("Иван", first)!;
        var anna = repository.AddEmployee("Анна", first.Id)!;
        var olga = repository.AddEmployee("Ольга", second.Id)!;

        Assert.Same(scope.Context, repository.Context);
        Assert.Equal(new[] { first, second }, scope.Context.Companies);
        Assert.Same(first, repository.GetCompany(first.Id));
        Assert.Same(second, repository.GetCompany(second.Id));
        Assert.Same(ivan, repository.GetEmployee(ivan.Id, first.Id));
        Assert.Same(anna, repository.GetEmployee(anna.Id, first.Id));
        Assert.Same(olga, repository.GetEmployee(olga.Id, second.Id));
        Assert.Equal(new[] { ivan, anna }, repository.GetEmployees(first));
        Assert.Same(olga, Assert.Single(repository.GetEmployees(second)));
        Assert.Same(first, ivan.Company);
        Assert.Same(first, anna.Company);
        Assert.Same(second, olga.Company);
        Assert.Equal(ivan.Id, olga.Id);
    }

    [Fact]
    public void RemoveCompany_CascadesToBothEmployeesAndPreservesOtherCompany()
    {
        using var scope = new TestScope();
        var repository = scope.Repository;
        var removed = repository.AddCompany("Удаляемая")!;
        var retained = repository.AddCompany("Остаётся")!;
        var first = repository.AddEmployee("Иван", removed)!;
        var second = repository.AddEmployee("Анна", removed)!;
        var third = repository.AddEmployee("Ольга", retained)!;

        repository.RemoveCompany(removed);

        Assert.Null(repository.GetCompany(removed.Id));
        Assert.Null(repository.GetEmployee(first.Id, removed.Id));
        Assert.Null(repository.GetEmployee(second.Id, removed.Id));
        Assert.Empty(removed.Employees);
        Assert.Null(first.Company);
        Assert.Null(second.Company);
        Assert.Equal(removed.Id, first.CompanyId);
        Assert.Equal(removed.Id, second.CompanyId);
        Assert.Same(retained, Assert.Single(scope.Context.Companies));
        Assert.Same(third, repository.GetEmployee(third.Id, retained.Id));
        Assert.Same(retained, third.Company);
    }

    [Fact]
    public void DisposedFactory_RejectsAllCreationOperationsWithoutChanges()
    {
        using var scope = new TestScope();
        var company = scope.Factory.CreateCompany("Компания");
        scope.Factory.Dispose();
        scope.Factory.Dispose();

        var createError = Record.Exception(() => scope.Repository.AddCompany("Другая"));
        var byIdError = Record.Exception(() => scope.Repository.AddEmployee("Иван", company.Id));
        var byCompanyError = Record.Exception(() => scope.Repository.AddEmployee("Иван", company));

        Assert.IsType<ObjectDisposedException>(createError);
        Assert.IsType<ObjectDisposedException>(byIdError);
        Assert.IsType<ObjectDisposedException>(byCompanyError);
        Assert.Same(company, Assert.Single(scope.Context.Companies));
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void MissingDependencies_AreRejected()
    {
        using var scope = new TestScope();

        var repositoryError = Record.Exception(() => new Repository(null!));
        var factoryError = Record.Exception(() => new CEFactory(null!));
        var registrationError = Record.Exception(() => scope.Repository.FactoryRegistration(null!));

        Assert.IsType<ArgumentNullException>(repositoryError);
        Assert.IsType<ArgumentNullException>(factoryError);
        Assert.IsType<ArgumentNullException>(registrationError);
    }

    [Fact]
    public void EachContextStartsEmptyAndHoldsIndependentState()
    {
        using var first = new TestScope();
        using var second = new TestScope();
        var initiallyEmpty = first.Repository.GetCompanies();

        var company = first.Factory.CreateCompany("Компания");

        Assert.Empty(initiallyEmpty);
        Assert.Same(company, Assert.Single(first.Context.Companies));
        Assert.Empty(second.Context.Companies);
    }

    [Fact]
    public void Dtos_StoreSimpleDataAndRoundTripThroughJson()
    {
        var dto = new CompanyDto();
        Assert.Empty(dto.Employees);
        Assert.Empty(dto.Name);
        var employee = new EmployeeDto();
        Assert.Empty(employee.Name);
        dto.Id = 4;
        dto.Name = "Компания";
        employee.Id = 6;
        employee.Name = "Иван";
        employee.CompanyId = dto.Id;
        dto.Employees = [employee];

        var result = JsonSerializer.Deserialize<CompanyDto>(JsonSerializer.Serialize(dto));

        Assert.NotNull(result);
        Assert.Equal(4, result.Id);
        Assert.Equal("Компания", result.Name);
        var restoredEmployee = Assert.Single(result.Employees);
        Assert.Equal(6, restoredEmployee.Id);
        Assert.Equal("Иван", restoredEmployee.Name);
        Assert.Equal(result.Id, restoredEmployee.CompanyId);
    }
}
