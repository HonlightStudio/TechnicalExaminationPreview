using TechnicalExamination.Domain.Base;
using TechnicalExamination.Domain.Cities;
using TechnicalExamination.Domain.Users;

namespace TechnicalExamination.Domain.States;

public class State : BaseEntity
{
    public string StateName { get; set; }
    
    public List<City> Cities { get; set; }
}