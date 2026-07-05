using Podcast.Models;

namespace Podcast.Repositories;

public interface IEpisodeRepository
{
    Task<int> InsertAsync(Episode episode);
    Task<IEnumerable<Episode>> GetByPodcastAsync(int idPodcast);
    Task<Episode?> GetAudioAsync(int idEpisode);
    Task<IEnumerable<Episode>> SearchAsync(string? keyword, string? category);
}
