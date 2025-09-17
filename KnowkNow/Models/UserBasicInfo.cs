using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KnowkNow.Models;

/// <summary>
/// 用户的基础信息
/// </summary>
public class UserBasicInfo
{
    [Key]
    public int UniqueID { get; set; }

    public string Email { get; set; }

    /// <summary>
    /// 用户名，当以 __DEL 开头时，表示用户已删除，不应该显示
    /// </summary>
    public string Name { get; set; }
}

/// <summary>
/// 用户的安全验证信息，存储使用某种方式验证的结果，用于比较
/// </summary>
public class UserBasicSecurityInfo
{
    [Key]
    public int UniqueID { get; set; }

    [ForeignKey(nameof(UserBasicInfo.UniqueID))]
    public int UserID { get; set; }

    public string Value { get; set; }

    public DateTime LastUpdateTime { get; set; }
}

/// <summary>
/// 知识的基础信息，包含上传者、可用于搜索的标题、种类、上传时间等
/// </summary>
public class KnowledgeBasicInfo
{
    [Key]
    public int UniqueID { get; set; }

    [ForeignKey(nameof(UserBasicInfo.UniqueID))]
    public int UploaderID { get; set; }

    public string Title { get; set; }

    public string Type { get; set; }

    public DateTime UploadTime { get; set; }
}

/// <summary>
/// 知识的内容
/// </summary>
public class KnowledgeContent
{
    [Key]
    public int UniqueID { get; set; }

    [ForeignKey(nameof(KnowledgeBasicInfo.UniqueID))]
    public int KnowledgeID { get; set; }

    public byte[] Content { get; set; }
}

/// <summary>
/// 知识上传记录，包含时间（开始与结束），在知识上传后自动生成
/// </summary>
public class KnowledgeUploadRecord
{
    [Key]
    public int UniqueID { get; set; }

    [ForeignKey(nameof(UserBasicInfo.UniqueID))]
    public int KnowledgeID { get; set; }

    public DateTime TimeBegin { get; set; }

}

/// <summary>
/// 知识的下载记录，包含时间（开始和结束）
/// </summary>
public class KnowledgeDownloadRecord
{
    [Key]
    public int UniqueID { get; set; }

    [ForeignKey(nameof(UserBasicInfo.UniqueID))]
    public int KnowledgeID { get; set; }

    [ForeignKey(nameof(UserBasicInfo.UniqueID))]
    public int DownloaderID { get; set; }

    public DateTime TimeBegin { get; set; }
}

public class UserBlackroomRecord
{
    [Key]
    public int UniqueID { get; set; }

    [ForeignKey(nameof(UserBasicInfo.UniqueID))]
    public int UserID { get; set; }
    public DateTime TimeBegin { get; set; }

    [ForeignKey(nameof(KnowledgeBasicInfo.UniqueID))]
    public int DescriptionKnowledgeID { get; set; }
}

