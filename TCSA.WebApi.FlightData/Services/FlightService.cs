using TCSA.WebApi.FlightData.Data;
using TCSA.WebApi.FlightData.Models;

namespace TCSA.WebApi.FlightData.Services;

public interface IFlightService
{
    public List<Flight> GetAllFlights();
    public Flight? GetFlightById(int id);
    public Flight CreateFlight(Flight flight);
    public Flight UpdateFlight(int flightId, Flight flightInfo);
    public string? DeleteFlight(int flightId);
}
public class FlightService : IFlightService
{
    private readonly FlightsDbContext _flightsDbContext;

    public FlightService(FlightsDbContext flightsDbContext)
    {
        _flightsDbContext = flightsDbContext;
    }
    public List<Flight> GetAllFlights()
    {

    }

    public Flight? GetFlightById(int id)
    {

    }

    public Flight CreateFlight(Flight flight)
    {

    }

    public Flight UpdateFlight(int flightId, Flight flightInfo)
    {

    }

    public string? DeleteFlight(int flightId)
    {

    }
}
