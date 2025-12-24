using FlightAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightAPI.Data
{
    public class flightcontext:DbContext
    {

       
            public flightcontext(DbContextOptions<flightcontext> options)
            : base(options)
            {
            }

            public DbSet<Flight> flight{ get; set; }
        





    }
}
