using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using Pubs.Application.Exceptions;

namespace Pubs.Infrastructure.Shared
{
    internal static class SqlErrorTranslator
    {
        public static async Task<T> RunAsync<T>(Func<Task<T>> action)
        {
            try
            {
                return await action();
            }
            catch (SqlException ex) when (ex.Number is 2627 or 2601)
            {
                // Violation de PK / index unique
                throw new ConflictException("Cette ressource existe déjà.", ex);
            }
            catch (SqlException ex) when (ex.Number is 547)
            {
                // Violation de FK ou de CHECK
                throw new ConflictException("L'opération viole une contrainte d'intégrité.", ex);
            }
            catch (SqlException ex) when (ex.Number is -2 or 53 or 4060 or 18456)
            {
                // timeout, serveur introuvable, base inaccessible, login refusé
                throw new DataStoreUnavailableException("La base de données est indisponible.", ex);
            }
            // Tout le reste remonte tel quel → 500
        }
    }
}
