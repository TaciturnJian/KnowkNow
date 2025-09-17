using Microsoft.AspNetCore.Components.Forms;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KnowkNow.Models;

public class KnowledgeUploadModel
{
    public string Title { get; set; }

    public string Type { get; set; }

    public byte[] Content { get; set; }
}

public class KnowledgeSearchModel
{
    public string? TitleFilter { get; set; }
    public string? TypeFilter { get; set; }
    public int? UploaderFilter { get; set; }
    public DateTime? TimeBegin { get; set; }
    public DateTime? TimeEnd { get; set; }
}

public class KnowledgeDisplayModel
{
    [Key]
    public int UniqueID { get; set; }

    [ForeignKey(nameof(UserBasicInfo.UniqueID))]
    public int UploaderID { get; set; }

    /// <summary>
    /// 知识的标题，当以 __DEL 开头时，表示知识已删除，不应该显示
    /// </summary>
    public string Title { get; set; }

    public string Type { get; set; }

    public DateTime UploadTime { get; set; }

    public int DownloadCount { get; set; }
}

