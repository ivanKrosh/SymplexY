using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Options;
using Morph.Contracts;
using Morph.Contracts.Service;
using Morph.DataAccess.Abstractions.Repositories;

namespace Morph.DataAccess.Repositories
{
    public class FacilityTypeRepository : IFacilityTypeRepository
    {
        private string _connectionString;

        public FacilityTypeRepository(IOptions<AppSettings> appSettings)
        {
            _connectionString = appSettings.Value.ConnectionString;
        }

        public async Task<IEnumerable<FacilityType>> GetByParentId(int parentId)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            string query = @"SELECT id,
                                    name,
                                    emergencylevel
                             FROM FacilityType
                             WHERE parentid = @parentId";

            return await conn.QueryAsync<FacilityType>(query, new { parentId = parentId});
        }
    }
}
