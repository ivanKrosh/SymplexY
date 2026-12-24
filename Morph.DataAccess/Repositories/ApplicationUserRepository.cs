using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Dapper;
using Morph.Contracts;
using Morph.Contracts.Identity;
using Morph.DataAccess.Abstractions.Repositories;

namespace Morph.DataAccess.Repositories
{
    public class ApplicationUserRepository : IApplicationUserRepository
    {
        private readonly string _connectionString;

        public ApplicationUserRepository(IOptions<AppSettings> settings)
        {
            _connectionString = settings.Value.ConnectionString;
        }

        public async Task<ApplicationUser> GetByTelegramId(long telegramId)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            string query = @"SELECT *
                             FROM ApplicationUser
                             WHERE telegramId = @telegramId";

            IEnumerable<ApplicationUser> user = await conn.QueryAsync<ApplicationUser>(query, new { telegramId = telegramId });
            return user.FirstOrDefault();
        }

        public async Task Add(ApplicationUser user)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            string query = $@"INSERT INTO ApplicationUser
                              (telegramid, name, surname, phone, email, lon, lat)
                              VALUES
                              (@{nameof(ApplicationUser.TelegramId)}, @{nameof(ApplicationUser.Name)}, 
                               @{nameof(ApplicationUser.Surname)}, @{nameof(ApplicationUser.Phone)}, 
                               @{nameof(ApplicationUser.Email)}, @{nameof(ApplicationUser.Lon)}, @{nameof(ApplicationUser.Lat)})";



            await conn.ExecuteAsync(query, user);
        }
    }
}
