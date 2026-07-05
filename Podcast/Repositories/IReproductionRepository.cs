using Podcast.Models;

namespace Podcast.Repositories;

public interface IReproductionRepository
{
    Task<int> InsertAsync(Reproduction reproduction);
    Task<IEnumerable<Reproduction>> GetByUserAsync(int idUser);
}
