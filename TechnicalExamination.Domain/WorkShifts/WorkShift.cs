using TechnicalExamination.Domain.Base;
using TechnicalExamination.Domain.ExaminationStations;

namespace TechnicalExamination.Domain.WorkShifts;

public class WorkShift : BaseEntity
{
    public int StationId { get; set; }
    
    public int StartHour { get; set; }
    public int EndHour { get; set; }
    
    public ExaminationStation? Station { get; set; }
}