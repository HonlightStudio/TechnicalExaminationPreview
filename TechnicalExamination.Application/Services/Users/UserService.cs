using TechnicalExamination.Application.Dtos;
using TechnicalExamination.Application.PasswordHasher;
using TechnicalExamination.Application.Services.Users.UserExtensions;
using TechnicalExamination.Domain.Users;

namespace TechnicalExamination.Application.Services.Users;

public class UserService(IUserRepository userRepository) : IUserService
{
    public async Task RegisterUser(UserRegisterDto userDto)
    {
        await userRepository.AddAsync(userDto.ToUser());
    }

    public async Task<UserDto> LoginUser(UserLoginDto userDto)
    {
        var user = await userRepository.GetUserByUserNameAsync(userDto.UserName);
        if (user is null)
            throw new Exception("User not found");
        if(!userDto.Password.VerifyPassword(user.PasswordHash))
            throw new Exception("Password doesn't match");
        return user.ToDto();
            
    }

    public async Task<List<UserDto>> GetAllUsers(int  page, int pageSize)
    {
        var users = await userRepository.GetAllAsync(page, pageSize);
        return users.Select(u => u.ToDto()).ToList();
    }

    public async Task<UserDto> GetUserById(int id)
    {
        var user = await userRepository.GetByIdAsync(id);
        if (user is null)
            throw new Exception("User not found");
        return user.ToDto();
    }

    public async Task<UserDto> GetUserByUserName(string userName)
    {
        var user = await userRepository.GetUserByUserNameAsync(userName);
        if (user is null)
            throw new Exception("User not found");
        return user.ToDto();
    }

    public async Task VerifyPhoneNumber(int userId, string code)
    {
        var user = await userRepository.GetByIdAsync(userId);
        if (user is null)
            throw new Exception("User not found");
        
        if(VerifyPhone(user.PhoneNumber, code))
            await userRepository.VerifyPhoneNumberAsync(userId);
    }


    //masalan in yekari mikone
    private bool VerifyPhone(string phone, string code)
    {
        throw new NotImplementedException();
    }
}