
using KnowkNow.Models;

namespace KnowkNow.Services;

public class KnowledgeService
{
    private readonly DatabaseService _dbService;
    private readonly AuthService _authService;

    private bool CanUserUpload()
    {
        return _authService.IsAuthenticated && _authService.CurrentUser is not null;
    }

    public KnowledgeService(DatabaseService dbService, AuthService authService)
    {
        _dbService = dbService;
        _authService = authService;
    }

    // 创建知识条目
    public async Task<bool> CreateKnowledge(KnowledgeUploadModel knowledge)
    {
        try
        {
            if (!CanUserUpload())
                return false;

            await using var context = await _dbService.GetDbContextAsync();

            var result = await context.UploadNewKnowledge(_authService.CurrentUser!.UniqueID, knowledge.Title, knowledge.Type, knowledge.Content) is not null;
            if (result == false)
                return false;

            var knowledge_content = await context.FindKnowledgeBasicInfo(_authService.CurrentUser.UniqueID, knowledge.Title);

            if (knowledge_content is null)
                return false;

            var record = new KnowledgeUploadRecord
            {
                KnowledgeID = knowledge_content.UniqueID,
                TimeBegin = DateTime.UtcNow
            };

            await context.CreateUploadRecord(record);

            return true;
        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex);
            return false;
        }

    }

    // 搜索知识条目
    public async Task<List<KnowledgeBasicInfo>> SearchKnowledge(KnowledgeSearchModel search)
    {

        await using var context = await _dbService.GetDbContextAsync();

        return await context.SearchKnowledge(search) ?? new List<KnowledgeBasicInfo>();
    }

    // 删除知识条目
    public async Task DeleteKnowledge(int uniqueId)
    {
        await using var context = await _dbService.GetDbContextAsync();

        await context.DeleteKnowledge(uniqueId);
    }

    // 下载文件内容
    public async Task<byte[]?> DownloadFile(int uniqueId)
    {
        await using var context = await _dbService.GetDbContextAsync();

        var content = await context.DownloadContent(uniqueId);
        if (content is null)
            return null;

        var record = new KnowledgeDownloadRecord
        {
            KnowledgeID = uniqueId,
            DownloaderID = _authService.CurrentUser!.UniqueID,
            TimeBegin = DateTime.UtcNow
        };

        await context.CreateDownloadRecord(record);

        return content.Content;
    }

    public async Task<KnowledgeDisplayModel?> GetDisplay(int uniqueId)
    {
        await using var context = await _dbService.GetDbContextAsync();

        var basic = await context.FindKnowledgeBasicInfo(uniqueId);
        var count = await context.GetDownloadCount(uniqueId);
        if (basic is null || count is null)
            return null;

        var display = new KnowledgeDisplayModel();
        display.UniqueID = basic.UniqueID;
        display.Title = basic.Title;
        display.UploadTime = basic.UploadTime;
        display.Type = basic.Type;
        display.UploaderID = basic.UploaderID;
        display.DownloadCount = (int)count;
        return display;
    }

}
