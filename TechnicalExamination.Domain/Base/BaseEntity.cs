using System.ComponentModel.DataAnnotations;

namespace TechnicalExamination.Domain.Base;

public abstract class BaseEntity
{
    [Key]public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }



    


    protected void Touch()
    {
        UpdatedAt = DateTime.UtcNow;
    }


    
}