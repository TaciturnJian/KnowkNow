using BootstrapBlazor.Components;

using KnowkNow.Models;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System.Text;

namespace KnowkNow.Data;

public class DatabaseContext : DbContext
{
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
    {
    }

    public DbSet<UserBasicInfo> UserBasicInfos { get; set; }
    public DbSet<UserBasicSecurityInfo> UserBasicSecurityInfos { get; set; }

    public DbSet<KnowledgeBasicInfo> KnowledgeBasicInfos { get; set; }
    public DbSet<KnowledgeUploadRecord> KnowledgeUploadRecords { get; set; }
    public DbSet<KnowledgeDownloadRecord> KnowledgeDownloadRecords { get; set; }
    public DbSet<KnowledgeContent> KnowledgeContents { get; set; }
    public DbSet<UserBlackroomRecord> UserBlackroomRecords { get; set; }

    public async Task<UserBasicInfo?> FindUserBasicInfoByEmail(string email)
    {
        return await UserBasicInfos
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Email == email);
    }

    public async Task<UserBasicInfo?> FindUserBasicInfoById(int userId)
    {
        return await UserBasicInfos
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.UniqueID == userId);
    }

    public async Task<UserBasicSecurityInfo?> FindUserBasicSecurityInfo(int userId)
    {
        return await UserBasicSecurityInfos
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.UniqueID == userId);
    }

    public async Task<UserBasicSecurityInfo?> FindUserBasicSecurityInfo(string email)
    {
        var basic = await FindUserBasicInfoByEmail(email);
        if (basic is null)
            return null;
        return await FindUserBasicSecurityInfo(basic.UniqueID);
    }

    public async Task<UserBasicInfo?> RegisterNewUser(string email, string name, string value)
    {
        var user = new UserBasicInfo
        {
            Email = email,
            Name = name
        };

        var old_user = await FindUserBasicInfoByEmail(email);
        if (old_user is not null)
            return null;

        await UserBasicInfos.AddAsync(user);
        await SaveChangesAsync();

        user = await FindUserBasicInfoByEmail(email);
        if (user is null)
            return null;

        var security = new UserBasicSecurityInfo
        {
            UserID = user.UniqueID,
            Value = value,
            LastUpdateTime = DateTime.UtcNow
        };
        await UserBasicSecurityInfos.AddAsync(security);
        await SaveChangesAsync();
        return await FindUserBasicInfoByEmail(email);
    }

    public async Task<KnowledgeBasicInfo?> FindKnowledgeBasicInfo(int userId, string title)
    {
        return await KnowledgeBasicInfos
            .AsNoTracking()
            .FirstOrDefaultAsync(knowledge => knowledge.UploaderID == userId && knowledge.Title == title);
    }

    public async Task<KnowledgeBasicInfo?> FindKnowledgeBasicInfo(int id)
    {
        return await KnowledgeBasicInfos
        .AsNoTracking()
            .FirstOrDefaultAsync(knowledge => knowledge.UniqueID == id);
    }

    public async Task<KnowledgeBasicInfo?> UploadNewKnowledge(int userId, string title, string type, byte[] content)
    {
        var knowledge = new KnowledgeBasicInfo
        {
            Title = title,
            Type = type,
            UploaderID = userId,
            UploadTime = DateTime.UtcNow
        };
        await KnowledgeBasicInfos.AddAsync(knowledge);
        await SaveChangesAsync();

        knowledge = await FindKnowledgeBasicInfo(userId, title);
        if (knowledge is null)
            return null;

        var knowledge_content = new KnowledgeContent
        {
            KnowledgeID = knowledge.UniqueID,
            Content = content
        };
        await KnowledgeContents.AddAsync(knowledge_content);
        await SaveChangesAsync();
        return knowledge;
    }

    public async Task<List<KnowledgeBasicInfo>?> SearchKnowledge(KnowledgeSearchModel search)
    {
        var query = KnowledgeBasicInfos.AsQueryable();

        if (!string.IsNullOrEmpty(search.TitleFilter))
        {
            query = query.Where(k => k.Title.Contains(search.TitleFilter));
        }

        if (!string.IsNullOrEmpty(search.TypeFilter))
        {
            query = query.Where(k => k.Type == search.TypeFilter);
        }

        if (search.UploaderFilter.HasValue)
        {
            query = query.Where(k => k.UploaderID == search.UploaderFilter.Value);
        }

        if (search.TimeBegin.HasValue)
        {
            query = query.Where(k => k.UploadTime >= search.TimeBegin.Value);
        }

        if (search.TimeEnd.HasValue)
        {
            query = query.Where(k => k.UploadTime <= search.TimeEnd.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<List<UserBasicInfo>?> SearchUser(UserSearchModel search)
    {
        var query = UserBasicInfos.AsQueryable();

        if (!string.IsNullOrEmpty(search.NameFilter))
        {
            query = query.Where(user => user.Name.Contains(search.NameFilter));
        }

        if (!string.IsNullOrEmpty(search.EmailFilter))
        {
            query = query.Where(user => user.Email.Contains(search.EmailFilter));
        }

        return await query.ToListAsync();
    }

    public async Task DeleteKnowledge(int knowledgeId)
    {
        try
        {
            var k = await FindKnowledgeBasicInfo(knowledgeId);
            if (k is null)
                return;

            if (k.Title.StartsWith("__DEL"))
                return;
            k.Title = $"__DEL{k.Title}";

            KnowledgeBasicInfos.Update(k);
            await SaveChangesAsync();

        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex);
        }
    }

    public async Task DeleteUser(int userId)
    {
        try
        {
            var u = await UserBasicInfos.FirstOrDefaultAsync(user => user.UniqueID == userId);
            if (u is null)
                return;

            if (u.Name.StartsWith("__DEL"))
                return;

            u.Name = $"__DEL{u.Name}";
            UserBasicInfos.Update(u);
            await SaveChangesAsync();

            var ks = await KnowledgeBasicInfos
                .Where(knowledge => knowledge.UploaderID == userId)
                .ToListAsync();

            if (ks is null)
                return;

            foreach (var k in ks)
            {
                if (k.Title.StartsWith("__DEL"))
                    continue;
                k.Title = $"__DEL{k.Title}";
                KnowledgeBasicInfos.Update(k);
                await SaveChangesAsync();
            }

        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex);
        }
    }

    public async Task<KnowledgeContent?> DownloadContent(int knowledgeId)
    {
        return await KnowledgeContents.FirstOrDefaultAsync(content => content.KnowledgeID == knowledgeId);
    }

    public async Task<int?> GetDownloadCount(int knowledge)
    {
        return await KnowledgeDownloadRecords
            .CountAsync(record => record.KnowledgeID == knowledge);
    }

    public async Task CreateDownloadRecord(KnowledgeDownloadRecord record)
    {
        await KnowledgeDownloadRecords.AddAsync(record);
        await SaveChangesAsync();
    }

    public async Task CreateUploadRecord(KnowledgeUploadRecord record)
    {
        await KnowledgeUploadRecords.AddAsync(record);
        await SaveChangesAsync();
    }
}
