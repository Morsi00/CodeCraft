using CodeCraft.Data;
using CodeCraft.Repositories;

namespace CodeCraft.UnitOfWork
{
    public class UnitOfWork_C : UnitOfWork_I
    {
        private readonly ApplicationDbContext _context;
        private readonly Dictionary<Type, object> _repositories = new();

        public ProjectRepository_I Projects { get; private set; }
        public ServiceRepository_I Services { get; private set; }
        public TeamMemberRepository_I TeamMembers { get; private set; }

        public IndustryRepository_I Industrys { get; private set; } 

        public ProjectRequestRepository_I ProjectRequests { get; private set; }

        public UnitOfWork_C(ApplicationDbContext context)
        {
            _context = context;
            Projects = new ProjectRepository_C(_context);
            Services = new ServiceRepository_C(_context);
            TeamMembers = new TeamMemberRepository_C(_context);
            Industrys = new IndustryRepository_C(_context);
            ProjectRequests = new ProjectRequestRepository_C(_context);
        }

        public GenericRepository_I<T> Repository<T>() where T : class
        {
            if (_repositories.TryGetValue(typeof(T), out var existingRepo))
            {
                return (GenericRepository_I<T>)existingRepo;
            }

            var newRepo = new GenericRepository_C<T>(_context);
            _repositories[typeof(T)] = newRepo;
            return newRepo;
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}