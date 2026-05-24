using TechnicalExamination.Domain.Base;
using TechnicalExamination.Domain.ExaminationReports;
using TechnicalExamination.Domain.Turns;
using TechnicalExamination.Domain.Users;

namespace TechnicalExamination.Domain.Cars;

public class Car : BaseEntity
{
    public string CarId { get; set; }
    public int? OwnerId { get; set; }
    
    
    public User? Owner { get; set; }
    public List<Turn> Turns { get; set; } = new();
    public List<ExaminationReport>? Reports { get; set; } = new ();
}