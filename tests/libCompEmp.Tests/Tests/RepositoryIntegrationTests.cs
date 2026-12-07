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
}
