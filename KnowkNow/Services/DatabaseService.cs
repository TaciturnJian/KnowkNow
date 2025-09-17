using KnowkNow.Data;

using Microsoft.EntityFrameworkCore;

namespace KnowkNow.Services;

public class DatabaseService
{
    private readonly IDbContextFactory<DatabaseContext> _dbContextFactory;

    public async Task<DatabaseContext> GetDbContextAsync()
    {
        return await _dbContextFactory.CreateDbContextAsync();
    }

    public DatabaseService(IDbContextFactory<DatabaseContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }
}

