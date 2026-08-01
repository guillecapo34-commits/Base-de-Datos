using Dapper;
using Microsoft.Data.Sqlite;
using Podcast.Models;

namespace Podcast.Repositories
{
    public class EpisodeRepository
    {
        private readonly string _connectionString;

        public EpisodeRepository(IConfiguration configuration)
        {
            this._connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }
        public async Task<int> InsertAsync(Episode episode)
        {
            using SqliteConnection conn = new SqliteConnection(this._connectionString);
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO EPISODIO
                    (id_podcast, titulo, descripcion, duracion, url_audio, audio_guid, audio_data)
                  VALUES
                    (@id_podcast, @titulo, @descripcion, @duracion, @url_audio, @audio_guid, @audio_data)
                  RETURNING id_episodio;",
                new
                {
                    id_podcast = episode.IdPodcast,
                    titulo = episode.Title,
                    descripcion = episode.Description,
                    duracion = episode.Duration,
                    url_audio = episode.UrlAudio,
                    audio_guid = episode.AudioGuid == Guid.Empty ? Guid.NewGuid() : episode.AudioGuid,
                    audio_data = episode.AudioData
                }
            );
        }
        public async Task<IEnumerable<Episode>> GetByPodcastAsync(int idPodcast)
        {
            using SqliteConnection conn = new SqliteConnection(this._connectionString);
            return await conn.QueryAsync<Episode>(
                @"SELECT id_episodio AS IdEpisode, id_podcast AS IdPodcast,
                  titulo AS Title, descripcion AS Description, duracion AS Duration,
                  url_audio AS UrlAudio, fecha_publicacion AS PublishTime,
                  audio_guid AS AudioGuid, audio_data AS AudioData
                  FROM EPISODIO WHERE id_podcast = @id_podcast
                  ORDER BY fecha_publicacion DESC",
                new { id_podcast = idPodcast }
            );
        }
        public async Task<Episode?> GetAudioAsync(int idEpisode)
        {
            using SqliteConnection conn = new SqliteConnection(this._connectionString);
            return await conn.QueryFirstOrDefaultAsync<Episode>(
                @"SELECT id_episodio AS IdEpisode, audio_data AS AudioData
                  FROM EPISODIO WHERE id_episodio = @id_episodio",
                new { id_episodio = idEpisode }
            );
        }
        public async Task<IEnumerable<Episode>> SearchAsync(string? keyword, string? category)
        {
            using SqliteConnection conn = new SqliteConnection(this._connectionString);
            return await conn.QueryAsync<Episode>(
                @"SELECT id_episodio AS IdEpisode, id_podcast AS IdPodcast,
                  titulo AS Title, descripcion AS Description, duracion AS Duration,
                  url_audio AS UrlAudio, fecha_publicacion AS PublishTime,
                  audio_guid AS AudioGuid
                  FROM EPISODIO
                  WHERE (@keyword IS NULL OR titulo LIKE '%' || @keyword || '%'
                         OR descripcion LIKE '%' || @keyword || '%')
                  ORDER BY fecha_publicacion DESC",
                new { keyword }
            );
        }
    }
}
