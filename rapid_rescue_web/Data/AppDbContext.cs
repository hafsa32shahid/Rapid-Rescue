using Crudwork.Models;
using Microsoft.EntityFrameworkCore;
using rapid_rescue_web.Models;
using RapidRescue.Models;
using Rescue.Models;

namespace RapidRescue.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor to pass options to the base DbContext
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSet for Users table
        public DbSet<Users> Users { get; set; }

        public DbSet<Roles> Roles { get; set; }

        public DbSet<AmbulanceRequest> AmbulancesRequests { get; set; }
        public DbSet<Driver> Drivers { get; set; }

        public DbSet<PatientInfo> PatientInfos { get; set; }

        public DbSet<Ambulance> Ambulances { get; set; }
        public DbSet<Contact> Contacts { get; set; }

        public DbSet<Feedback> Feedbacks { get; set; }


    }
}
