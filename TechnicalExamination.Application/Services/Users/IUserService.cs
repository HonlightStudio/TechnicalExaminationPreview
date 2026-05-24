using TechnicalExamination.Application.Dtos;

namespace TechnicalExamination.Application.Services.Users;

public interface IUserService
{
    public Task RegisterUser(UserRegisterDto useDto);
    public Task<UserDto> LoginUser(UserLoginDto useDto);
    
    public Task<List<UserDto>> GetAllUsers(int page, int pageSize);
    public Task<UserDto> GetUserById(int id);
    public Task<UserDto> GetUserByUserName(string userName);
    public Task VerifyPhoneNumber(int userId, string code);
}