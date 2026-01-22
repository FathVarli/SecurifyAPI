namespace Application.Dtos.User;

public class UpdateUserDto : CreateUserDto
{
    public Guid Id { get; set; }
}