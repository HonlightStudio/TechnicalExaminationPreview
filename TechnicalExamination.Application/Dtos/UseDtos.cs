namespace TechnicalExamination.Application.Dtos;

public class UserRegisterDto
{
    public UserRegisterDto(){}
    public UserRegisterDto(string userName, string password, string phoneNumber, int cityId)
    {
        UserName = userName;
        Password = password;
        PhoneNumber = phoneNumber;
        CityId = cityId;
    }

    public string UserName { get; set; } 
    public string Password { get; set; } 
    public string PhoneNumber { get; set; } 
    public int CityId { get; set; } 
}

public class UserLoginDto
{
    public UserLoginDto(){}
    public UserLoginDto(string userName, string password)
    {
        UserName = userName;
        Password = password;
    }

    public string UserName { get; set; } 
    public string Password { get; set; } 
}

public class UserDto
{
    public UserDto(){}
    public UserDto(string userName, string phoneNumber, bool isVerified)
    {
        UserName = userName;
        PhoneNumber = phoneNumber;
        IsVerified = isVerified;
    }

    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public bool IsVerified { get; set; }
}