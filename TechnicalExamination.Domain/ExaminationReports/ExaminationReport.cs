using TechnicalExamination.Domain.Base;
using TechnicalExamination.Domain.Cars;
using TechnicalExamination.Domain.ExaminationStations;

namespace TechnicalExamination.Domain.ExaminationReports;

public class ExaminationReport : BaseEntity
{
    public int StationId { get; set; }
    public int CarId { get; set; }
    public int LightsScore { get; set; }
    public int EngineScore { get; set; }
    public int TiresScore { get; set; }
    public int BreakScore { get; set; }
    
    
    public ExaminationStation? Station { get; set; }
    public Car? Car { get; set; }

}