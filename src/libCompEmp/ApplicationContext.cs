using System.Collections.ObjectModel;

namespace libCompEmp;

public class ApplicationContext : IDisposable
{
    public ObservableCollection<Company> Companies { get; }

    public ApplicationContext()
    {
        Companies = new ObservableCollection<Company>();
    }

    public void Dispose() => GC.SuppressFinalize(this);
}
