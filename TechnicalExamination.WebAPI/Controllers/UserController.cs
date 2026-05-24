using Microsoft.AspNetCore.Mvc;
using TechnicalExamination.Application.Dtos;
using TechnicalExamination.Application.Services.Users;

namespace TechnicalExamination.WebAPI.Controllers;
[Route("api/Users")]
public class UserController(IUserService userService) : ControllerBase
{
    

    [HttpGet("GetUser/{id}")]
    public async Task<ActionResult<UserDto>> GetUserById(int id)
    {
        try
        {
            var user = await userService.GetUserById(id);
            return Ok(user);
        }
        catch (Exception e)
        {
            return NotFound();
        }
    }



    [HttpPost("Login")]
    public async Task<ActionResult<UserDto>> Login([FromBody]UserLoginDto userLoginDto)
    {
        try
        {
            var user = await userService.LoginUser(userLoginDto);
            return Ok(user);
        }
        catch (Exception e)
        {
            return Forbid();
        }
    }

    [HttpPost("Register")]
    public async Task<ActionResult<UserDto>> Register([FromBody]UserRegisterDto userRegisterDto)
    {
        try
        {
            await userService.RegisterUser(userRegisterDto);
            return Ok(userRegisterDto);
        }
        catch (Exception e)
        {
            return BadRequest();
        }
    }
    
    
    [HttpGet("GetUserByUserName/{userName}")]
    public async Task<ActionResult<UserDto>> GetUserByIUserName(string userName)
    {
        try
        {
            var user = await userService.GetUserByUserName(userName);
            return Ok(user);
        }
        catch (Exception e)
        {
            return NotFound();
        }
    }

    [HttpGet("getUsers")]
    public async Task<ActionResult<List<UserDto>>> GetUsers([FromQuery] int page, [FromQuery] int pageSize)
    {
        return await userService.GetAllUsers(page, pageSize);
    }
    
}