using System.ComponentModel.DataAnnotations;
using TechnicalExamination.Domain.Base;
using TechnicalExamination.Domain.Cities;
using TechnicalExamination.Domain.ExaminationReports;
using TechnicalExamination.Domain.Turns;
using TechnicalExamination.Domain.WorkShifts;

namespace TechnicalExamination.Domain.ExaminationStations;

public class ExaminationStation : BaseEntity
{
    public string Name { get; set; }
    public int CityId { get; set; }
    [Range(0, 24 * 60)] public int ExamineTime { get; set; }


    public List<WorkShift> WorkShifts { get; set; } = new();
    public City? City { get; set; }
    public List<Turn> Turns { get; set; } = new();
    public List<ExaminationReport> Reports { get; set; } = new();
}