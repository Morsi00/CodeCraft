using CodeCraft.DTO;

namespace CodeCraft.Services
{
    public interface HomeService_I
    {
        Task<HomeDataDto> GetHomeDataAsync();
    }
}
