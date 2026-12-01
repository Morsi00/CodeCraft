using CodeCraft.Models;

namespace CodeCraft.Repositories
{
    public interface ServiceRepository_I : GenericRepository_I<Service>
    {
        Task<IEnumerable<Service>> GetActiveServicesOrderedAsync();
        Task<int> GetPublishedCountAsync();
    }
}