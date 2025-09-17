using System.ComponentModel.DataAnnotations;

namespace KnowkNow.Models;

public class UserSearchModel
{
    public string? NameFilter { get; set; }
    public string? EmailFilter { get; set; }
}


