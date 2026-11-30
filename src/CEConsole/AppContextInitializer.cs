using libCompEmp;

namespace CEConsole;

internal sealed class AppContextInitializer : IDisposable
{
    private readonly ApplicationContext _context;
    private readonly CEFactory _factory;

    public IRepository Repository { get; }

    public AppContextInitializer()
    {
        _context = new ApplicationContext();
        var repository = new Repository(_context);
        _factory = new CEFactory(repository);
        repository.FactoryRegistration(_factory);
        Repository = repository;
    }

    public void Dispose()
    {
        _factory.Dispose();
        _context.Dispose();
    }
}
