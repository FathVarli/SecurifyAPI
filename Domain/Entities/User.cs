using Domain.Common;
using Domain.Enums;
namespace Domain.Entities;

public class User : BaseEntity
{
    
    public string Email { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Department { get; set; }

    public bool IsActive { get; set; } = true;
    public Gender Gender { get; set; }

}