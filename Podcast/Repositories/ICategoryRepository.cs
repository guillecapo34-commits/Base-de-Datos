using Podcast.Models;

namespace Podcast.Repositories;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<int> InsertAsync(Category category);
}
