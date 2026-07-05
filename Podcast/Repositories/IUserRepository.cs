using Podcast.Models;

namespace Podcast.Repositories;

public interface IUserRepository
{
    Task<int> InsertAsync(UserC user);
    Task<IEnumerable<UserC>> GetAllAsync();
    Task<UserC?> GetByIdAsync(int id);
    Task<UserC?> LoginAsync(UserC user);

}
