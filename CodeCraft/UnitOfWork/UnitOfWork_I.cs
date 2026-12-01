using CodeCraft.Repositories;

namespace CodeCraft.UnitOfWork
{
    public interface UnitOfWork_I : IDisposable
    {
        ProjectRepository_I Projects { get; }
        ServiceRepository_I Services { get; }
        TeamMemberRepository_I TeamMembers { get; }
        IndustryRepository_I Industrys { get; }
        ProjectRequestRepository_I ProjectRequests { get; }
        // لأي جدول تاني ملوش Repository خاص لسه
        GenericRepository_I<T> Repository<T>() where T : class;

        Task<int> CompleteAsync();
    }
}