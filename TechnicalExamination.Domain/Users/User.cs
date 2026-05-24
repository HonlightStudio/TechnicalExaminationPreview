using TechnicalExamination.Domain.Base;
using TechnicalExamination.Domain.Cars;
using TechnicalExamination.Domain.Cities;
using TechnicalExamination.Domain.Turns;

namespace TechnicalExamination.Domain.Users;

public class User : BaseEntity
{
    public string Username { get; set; }
    public string PhoneNumber{get; set;}
    public bool IsVerified { get; set; }
    public string PasswordHash { get; set; }
    public int CityId { get; set; }
    public bool IsAdmin { get; set; }

    public City? City { get; set; }
    public List<Car> Cars { get; set; } = new();
    public List<Turn> Turns { get; set; } = new();
}