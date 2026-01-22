using Application.Dtos.User;
using Infrastructure.Configurations.Mapper;
using Infrastructure.Helpers.Results.Base;
using Infrastructure.Helpers.Results.DataResults;
using Infrastructure.Helpers.Results.Results;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.User;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapperAdapter _mapper;

    public UserService(IUnitOfWork unitOfWork, IMapperAdapter mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IDataResult<UserDto>> GetUserById(Guid id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user is null)
        {
            return new NotFoundDataResult<UserDto>("User not found");
        }

        var userDto = _mapper.Map<UserDto>(user);
        return new SuccessDataResult<UserDto>(userDto);
    }

    public async Task<IDataResult<List<UserDto>>> GetAllUsers()
    {
        var users = await _unitOfWork.Users.GetAllAsync();
        var userDtos = _mapper.Map<List<UserDto>>(users);
        return new SuccessDataResult<List<UserDto>>(userDtos);
    }

    public async Task<IResult> Create(CreateUserDto createUserDto)
    {
        var userExist = await _unitOfWork.Users.Query().AnyAsync(u => u.Email == createUserDto.Email);
        if (userExist)
            return new ErrorResult("User already exist");
        
        var willBeCreateUser = _mapper.Map<Domain.Entities.User>(createUserDto);
        await _unitOfWork.Users.AddAsync(willBeCreateUser);
        await _unitOfWork.SaveChangesAsync();
        return new SuccessResult("User created");
    }

    public async Task<IResult> Update(UpdateUserDto updateUserDto)
    {
        var isUserExist = await _unitOfWork.Users.GetByIdAsync(updateUserDto.Id);
        if (isUserExist is null)
            return new ErrorResult("User not found");
        
        
        var willBeCreateUser = _mapper.Map(updateUserDto,isUserExist);
        await _unitOfWork.Users.AddAsync(willBeCreateUser);
        await _unitOfWork.SaveChangesAsync();
        return new SuccessResult("User updated");
    }

    public async Task<IResult> Delete(Guid id)
    {
        var isUserExist = await _unitOfWork.Users.GetByIdAsync(id);
        if (isUserExist is null)
            return new ErrorResult("User not found");
        
        _unitOfWork.Users.Remove(isUserExist);
        await _unitOfWork.SaveChangesAsync();
        return new SuccessResult("User removed");
    }
}