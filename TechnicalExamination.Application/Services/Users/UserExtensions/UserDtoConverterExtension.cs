using TechnicalExamination.Application.Dtos;
using TechnicalExamination.Application.PasswordHasher;
using TechnicalExamination.Domain.Users;

namespace TechnicalExamination.Application.Services.Users.UserExtensions;

public static class UserDtoConverterExtension
{
    public static UserDto ToDto(this User user)
    {
        return new UserDto(user.Username, user.PhoneNumber, user.IsVerified);
    }

    public static User ToUser(this UserRegisterDto userDto)
    {
        var user = new User()
        {
            IsAdmin = false,
            Username = userDto.UserName,
            PhoneNumber = userDto.PhoneNumber,
            IsVerified = false,
            PasswordHash = userDto.Password.HashPassword(),
            CityId = userDto.CityId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt =  DateTime.UtcNow
        };
        return user;
    }
}