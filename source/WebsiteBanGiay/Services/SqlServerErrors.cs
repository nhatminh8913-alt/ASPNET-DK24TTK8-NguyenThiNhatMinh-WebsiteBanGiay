using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace WebsiteBanGiay.Services;

internal static class SqlServerErrors
{
    public static bool IsDatabaseFailure(Exception exception) =>
        exception is DbUpdateException || FindSqlException(exception) is not null;

    public static bool IsDeadlock(Exception exception) => FindSqlException(exception)?.Number == 1205;

    private static SqlException? FindSqlException(Exception exception)
    {
        for (Exception? cause = exception; cause is not null; cause = cause.InnerException)
        {
            if (cause is SqlException sql)
                return sql;
        }

        return null;
    }
}
