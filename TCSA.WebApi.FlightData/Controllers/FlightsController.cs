using Microsoft.AspNetCore.Mvc;
using TCSA.WebApi.FlightData.Models;
using TCSA.WebApi.FlightData.Services;

namespace TCSA.WebApi.FlightData.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FlightsController : ControllerBase
{
    private readonly IFlightService _flightService;

    public FlightsController(IFlightService flightService)
    {
        _flightService = flightService;
    }

    [HttpGet]
    public ActionResult<List<Flight>> GetAllFlights()
    {
        return Ok(_flightService.GetAllFlights());
    }

    [HttpGet("{id}")]
    public ActionResult<Flight> GetFlightById(int id)
    {
        var result = _flightService.GetFlightById(id);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    public ActionResult<Flight> CreateFlight(Flight flight)
    {
        return Ok(_flightService.CreateFlight(flight));
    }

    [HttpPut("{id}")]
    public ActionResult UpdateFlight(int id, Flight flightInfo)
    {
        var result = _flightService.UpdateFlight(id, flightInfo);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public ActionResult<string> DeleteFlight(int id)
    {
        var result = _flightService.DeleteFlight(id);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

}
