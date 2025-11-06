using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using School.Data.Enums;

namespace School.DB.Extentions
{
    /// <summary>
    /// DbContext extention class
    /// </summary>
    public static class DbContextExtention
    {
        /// <summary>
        /// Check database existence
        /// </summary>
        /// <param name="context">DbContext</param>
        /// <returns>DatabaseExistenceState</returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static DatabaseExistenceState DatabaseExists(this DbContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            try
            {
                bool isExist = ((RelationalDatabaseCreator)context.GetService<IDatabaseCreator>()).Exists();

                if (isExist)
                {
                    return DatabaseExistenceState.Exists;
                }

                return DatabaseExistenceState.DoesNotExist;
            }
            catch
            {
                return DatabaseExistenceState.DoesNotExist;
            }
        }
    }
}
