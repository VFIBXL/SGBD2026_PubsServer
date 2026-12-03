using Dapper;
using Microsoft.Data.SqlClient;
using Pubs.Application.publishers;
using Pubs.Domain;
using Pubs.Infrastructure.Shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;

namespace Pubs.Infrastructure.Publishers
{
    public class DapperPublisherRepository : IPublisherRepository
    {
        private readonly string _connectionString;

        public DapperPublisherRepository()
        {
            _connectionString = "Server=(local);Database=pubs;user=sa;password=Ephec+Woluwe;TrustServerCertificate=True;";
        }

        public Task AddAsync(Publisher publisher, CancellationToken cancellationToken)
        {
            //throw new NotImplementedException();
            return Task.CompletedTask;
        }

        public async Task<Publisher?> GetByIdAsync(string publisherId, CancellationToken cancellationToken)
        {
            string sql = Utils.LoadFileFromAssembly("GetByIdAsync.sql");

            using (IDbConnection connection = new SqlConnection(_connectionString))
            {

                var dbArgs = new { id = publisherId };

                PublisherDbRow? publisherRow = await connection.QueryFirstOrDefaultAsync<PublisherDbRow>(sql , dbArgs);

                return publisherRow?.ToDomain();
            }
        }
    }
}
