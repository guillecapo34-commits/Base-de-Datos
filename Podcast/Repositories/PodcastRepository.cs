using Dapper;
using Microsoft.Data.Sqlite;
using Podcast.Models;

namespace Podcast.Repositories
{
    public class PodcastRepository
    {
        private readonly string _connectionString;

        public PodcastRepository(IConfiguration configuration)
        {
            this._connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<int> InsertAsync(PodcastModel podcast)
        {
            using SqliteConnection conn = new SqliteConnection(this._connectionString);
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO PODCAST (id_usuario, titulo, descripcion, imagen_portada)
                  VALUES (@id_usuario, @titulo, @descripcion, @imagen_portada)
                  RETURNING id_podcast;",
                new
                {
                    id_usuario = podcast.IdUser,
                    titulo = podcast.Title,
                    descripcion = podcast.Description,
                    imagen_portada = podcast.Portrait
                }
            );
        }

        public async Task<IEnumerable<PodcastModel>> GetAllAsync()
        {
            using SqliteConnection conn = new SqliteConnection(this._connectionString);
            return await conn.QueryAsync<PodcastModel>(
                @"SELECT id_podcast AS IdPodcast, id_usuario AS IdUser,
                  titulo AS Title, descripcion AS Description,
                  imagen_portada AS Portrait, fecha_creacion AS CreationTime
                  FROM PODCAST"
            );
        }

        public async Task<IEnumerable<PodcastModel>> GetByUserAsync(int idUser)
        {
            using SqliteConnection conn = new SqliteConnection(this._connectionString);
            return await conn.QueryAsync<PodcastModel>(
                @"SELECT id_podcast AS IdPodcast, id_usuario AS IdUser,
                  titulo AS Title, descripcion AS Description,
                  imagen_portada AS Portrait, fecha_creacion AS CreationTime
                  FROM PODCAST WHERE id_usuario = @IdUser",
                new { IdUser = idUser }
            );
        }
    }
}
