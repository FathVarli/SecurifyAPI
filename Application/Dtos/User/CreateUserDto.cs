using Domain.Enums;

namespace Application.Dtos.User;

public class CreateUserDto
{
    public string Email { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Department { get; set; }

    public bool IsActive { get; set; } = true;
    public Gender Gender { get; set; }
}