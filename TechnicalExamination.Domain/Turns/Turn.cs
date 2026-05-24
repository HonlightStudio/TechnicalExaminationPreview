using TechnicalExamination.Domain.Base;
using TechnicalExamination.Domain.Cars;
using TechnicalExamination.Domain.ExaminationStations;
using TechnicalExamination.Domain.Users;

namespace TechnicalExamination.Domain.Turns;

public class Turn : BaseEntity
{
    public int UserId { get; set; }
    public int CarId { get; set; }
    public int StationId { get; set; }
    DateTime StartTime { get; set; }
    DateTime EndTime { get; set; }
    
    
    public User? User { get; set; }
    public Car? Car { get; set; }
    public ExaminationStation? Station { get; set; }
}