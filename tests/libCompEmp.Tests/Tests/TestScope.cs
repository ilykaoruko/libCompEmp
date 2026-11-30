namespace libCompEmp.Tests;

internal sealed class TestScope : IDisposable
{
    public ApplicationContext Context { get; }
    public Repository Repository { get; }
    public CEFactory Factory { get; }

    public TestScope(bool registerFactory = true)
    {
        Context = new ApplicationContext();
        Repository = new Repository(Context);
        Factory = new CEFactory(Repository);
        if (registerFactory)
            Repository.FactoryRegistration(Factory);
    }

    public void Dispose()
    {
        Factory.Dispose();
        Context.Dispose();
    }
}
