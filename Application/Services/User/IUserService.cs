using Application.Dtos.User;
using Infrastructure.Helpers.Results.Base;

namespace Application.Services.User;

public interface IUserService
{
    Task<IDataResult<UserDto>> GetUserById(Guid id);
    Task<IDataResult<List<UserDto>>> GetAllUsers();
    Task<IResult> Create(CreateUserDto createUserDto);
    Task<IResult> Update(UpdateUserDto updateUserDto);
    Task<IResult> Delete(Guid id);
}