using Podcast.Models;

namespace Podcast.Repositories;

public interface IPodcastRepository
{
    Task<int> InsertAsync(PodcastModel podcast);
    Task<IEnumerable<PodcastModel>> GetAllAsync();
    Task<IEnumerable<PodcastModel>> GetByUserAsync(int idUser);
}
