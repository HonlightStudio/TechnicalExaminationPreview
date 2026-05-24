using TechnicalExamination.Domain.Base;
using TechnicalExamination.Domain.ExaminationStations;
using TechnicalExamination.Domain.States;

namespace TechnicalExamination.Domain.Cities;

public class City : BaseEntity
{
    public string CityName { get; set; }
    public int StateId { get; set; }
    
    
    public State? State { get; set; }
    public List<ExaminationStation> Stations { get; set; } = new();
}