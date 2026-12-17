using Dapper;
using Microsoft.Data.SqlClient;
using Pubs.Application.publishers;
using Pubs.Domain;
using Pubs.Infrastructure.Shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using Microsoft.Extensions.Options;

namespace Pubs.Infrastructure.Publishers
{
    public class DapperPublisherRepository : IPublisherRepository
    {
        private readonly string _connectionString;

        public DapperPublisherRepository(IOptions<DatabaseOptions> databaseOptions)
        {
            _connectionString = databaseOptions.Value.ConnectionString;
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

        public Task UpdateAsync(Publisher publisher, CancellationToken cancellationToken)
        {
            string sql = Utils.LoadFileFromAssembly("UpdatePublisher.sql");

            using (IDbConnection connection = new SqlConnection(_connectionString))
            {
                var dbArgs = new
                {
                    id = publisher.Id,
                    name = publisher.Name,
                    city = publisher.City,
                    country = publisher.Country
                };
                connection.Execute(sql, dbArgs);
            }

            return Task.CompletedTask;
        }
    }
}
