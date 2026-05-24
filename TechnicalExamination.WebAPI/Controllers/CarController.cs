using Microsoft.AspNetCore.Mvc;
using TechnicalExamination.Application.Dtos;
using TechnicalExamination.Application.Services.Cars;

namespace TechnicalExamination.WebAPI.Controllers;

[Route("api/Cars")]
public class CarController(ICarService carService) : ControllerBase
{
    [HttpGet("getCar/{carId}")]
    public async Task<ActionResult<CarDto>> GetCarByIdAsync(int carId)
    {
        try
        {
            var car = await carService.GetCarByIdAsync(carId);
            return Ok(car);
        }
        catch (Exception e)
        {
            return NotFound();
        }
    }

    [HttpGet("getCarsByOwnerId/{ownerId}")]
    public async Task<ActionResult<List<CarDto>>> GetCarsByOwnerIdAsync(int ownerId)
    {
        try
        {
            var cars = await carService.GetCarsByOwnerIdAsync(ownerId);
            return Ok(cars);
        }
        catch (Exception e)
        {
            return NotFound();
        }
    }

    [HttpGet("getCarsByCarId/{carId}")]
    public async Task<ActionResult<CarDto>> GetCarByCarIdAsync(string carId)
    {
        try
        {
            var car = await carService.GetCarByCarIdAsync(carId);
            return Ok(car);
        }
        catch (Exception e)
        {
            return NotFound();
        }
    }

    [HttpPost("createCar")]
    public async Task<IActionResult> CreateCarAsync([FromBody] CarDto carDto)
    {
        try
        {
            await carService.AddCarAsync(carDto);
            return Ok();
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}