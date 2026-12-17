using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Pubs.Application.publishers;
using Pubs.Application.Publishers;
using Pubs.Domain;
using Pubs.Infrastructure.Shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;

namespace Pubs.Infrastructure.Authors
{
    public class DapperAuthorRepository : IAuthorRepository
    {
        private readonly string _connectionString;

        public DapperAuthorRepository(IOptions<DatabaseOptions> databaseOptions)
        {
            _connectionString = databaseOptions.Value.ConnectionString;
        }

        public Task<bool> DeleteAuthorWithTitleLinksAsync(string authorId, CancellationToken cancellationToken)
        {
             return SqlErrorTranslator.RunAsync(async () =>
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {
                    // Start a transaction to ensure both deletions are atomic
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Delete from titleauthor table first to maintain referential integrity
                            string deleteTitleAuthorSql = "DELETE FROM titleauthor WHERE au_id = @AuthorId";
                            await connection.ExecuteAsync(deleteTitleAuthorSql, new { AuthorId = authorId }, transaction);
                            // Then delete from authors table
                            string deleteAuthorSql = "DELETE FROM authors WHERE au_id = @AuthorId";
                            int rowsAffected = await connection.ExecuteAsync(deleteAuthorSql, new { AuthorId = authorId }, transaction);
                            // Commit the transaction if both deletions were successful
                            transaction.Commit();
                            return rowsAffected > 0; // Return true if an author was deleted
                        }
                        catch
                        {
                            // Rollback the transaction in case of an error
                            transaction.Rollback();
                            throw; // Re-throw the exception to be handled by the caller
                        }
                    }
                }
            });
        }
    }
    //    public Task AddAsync(Publisher publisher, CancellationToken cancellationToken)
    //    {
    //        //throw new NotImplementedException();
    //        return Task.CompletedTask;
    //    }

    //    public async Task<Publisher?> GetByIdAsync(string publisherId, CancellationToken cancellationToken)
    //    {
    //        return await SqlErrorTranslator.RunAsync(async () =>
    //        {
    //            string sql = Utils.LoadFileFromAssembly("GetByIdAsync.sql");

    //            using (IDbConnection connection = new SqlConnection(_connectionString))
    //            {

    //                var dbArgs = new { id = publisherId };

    //                PublisherDbRow? publisherRow = await connection.QueryFirstOrDefaultAsync<PublisherDbRow>(sql, dbArgs);

    //                return publisherRow?.ToDomain();
    //            }
    //        });
    //    }

    //    public async Task UpdateAsync(Publisher publisher, CancellationToken cancellationToken)
    //    {
    //        await SqlErrorTranslator.RunAsync(async () =>
    //        {

    //            string sql = Utils.LoadFileFromAssembly("UpdatePublisher.sql");

    //            using (IDbConnection connection = new SqlConnection(_connectionString))
    //            {
    //                var dbArgs = new
    //                {
    //                    id = publisher.Id,
    //                    name = publisher.Name,
    //                    city = publisher.City,
    //                    country = publisher.Country
    //                };
    //                await connection.ExecuteAsync(sql, dbArgs);
    //            }

    //            return Task.CompletedTask;
    //        });
    //    }
            
    //}
}
