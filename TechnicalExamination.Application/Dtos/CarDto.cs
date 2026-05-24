namespace TechnicalExamination.Application.Dtos;

public class CarDto
{
    public CarDto(){}
    public CarDto(string carId, int? ownerId = -1, string? ownerUserName = "Unknown")
    {
        CarId = carId;
        OwnerId = ownerId;
        OwnerUserName = ownerUserName;
    }


    public string CarId { get; set; }
    public int? OwnerId { get; set; }
    public string? OwnerUserName { get; set; } 
}
