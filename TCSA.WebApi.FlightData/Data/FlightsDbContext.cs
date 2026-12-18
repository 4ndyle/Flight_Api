using Microsoft.EntityFrameworkCore;
using TCSA.WebApi.FlightData.Models;

namespace TCSA.WebApi.FlightData.Data;

public class FlightsDbContext : DbContext
{
    public FlightsDbContext(DbContextOptions options) : base(options)
    {

    }

    public DbSet<Flight> Flights { get; set; }
}
