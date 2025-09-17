
using KnowkNow.Models;

namespace KnowkNow.Services;

public class UserService
{
    private readonly DatabaseService _dbService;
    private readonly AuthService _authService;

    public UserService(DatabaseService dbService, AuthService authService)
    {
        _dbService = dbService;
        _authService = authService;
    }

    // 搜索知识条目
    public async Task<List<UserBasicInfo>> SearchUser(UserSearchModel search)
    {
        await using var context = await _dbService.GetDbContextAsync();

        return await context.SearchUser(search) ?? new List<UserBasicInfo>();
    }

    public async Task<UserBasicInfo?> GetUser(int uniqueId)
    {
        await using var context = await _dbService.GetDbContextAsync();

        return await context.FindUserBasicInfoById(uniqueId);
    }

    public async Task DeleteUser(int uniqueId)
    {
        await using var context = await _dbService.GetDbContextAsync();
        await context.DeleteUser(uniqueId);
    }
}

