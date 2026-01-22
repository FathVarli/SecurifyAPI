using Application.Dtos.User;
using Application.Services.User;
using Infrastructure.Helpers.Results.Base;
using Microsoft.AspNetCore.Mvc;

namespace SecurifyAPI.Controllers;

[ApiController]
public class UserController(IUserService userService) : ControllerBase
{

    [HttpGet]
    [Route("/user/{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await userService.GetUserById(id);
        return result.Status == StatusTypeEnum.Success ? Ok(result) : BadRequest(result.Message);
    }
    
    [HttpGet]
    [Route("/users")]
    public async Task<IActionResult> GetAll()
    {
        var result = await userService.GetAllUsers();
        return Ok(result);
    }

    [HttpPost]
    [Route("/user")]
    public async Task<IActionResult> Create([FromBody] CreateUserDto user)
    {
        var result = await userService.Create(user);
        return result.Status == StatusTypeEnum.Success ? Ok(result) : BadRequest(result.Message);
    }
    
    [HttpPut]
    [Route("/user")]
    public async Task<IActionResult> Update([FromBody] UpdateUserDto user)
    {
        var result = await userService.Update(user);
        return result.Status == StatusTypeEnum.Success ? Ok(result) : BadRequest(result.Message);
    }
    
    [HttpDelete]
    [Route("/user/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await userService.Delete(id);
        return result.Status == StatusTypeEnum.Success ? Ok(result) : BadRequest(result.Message);
    }
}
