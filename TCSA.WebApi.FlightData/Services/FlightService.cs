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
        var allFlights = _flightsDbContext.Flights;
        return allFlights.ToList();
    }   

    public Flight? GetFlightById(int id)
    {
        Flight savedFlight = _flightsDbContext.Flights.Find(id);
        return savedFlight;
    }

    public Flight CreateFlight(Flight flight)
    {
        var savedFlight = _flightsDbContext.Flights.Add(flight);
        _flightsDbContext.SaveChanges();
        
        return savedFlight.Entity;
    }

    public Flight UpdateFlight(int flightId, Flight flightInfo)
    {
        // find the flight to update
        Flight flightToUpdate = _flightsDbContext.Flights.Find(flightId);

        if (flightToUpdate is null)
        {
            return null;
        }

        // update the flight info
        _flightsDbContext.Entry(flightToUpdate).CurrentValues.SetValues(flightInfo);
        _flightsDbContext.SaveChanges();

        return flightToUpdate;
    }

    public string? DeleteFlight(int flightId)
    {
        // find the flight to delete
        Flight flightToDelete = _flightsDbContext.Flights.Find(flightId);

        if (flightToDelete is null)
        {
            return null;
        }

        // delete the flight 
        var deletedFlight = _flightsDbContext.Flights.Remove(flightToDelete);

        return $"Flight {deletedFlight.Entity.FlightNumber} deleted successfully"; 
    }
}
