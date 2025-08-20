using HospitalTask.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalTask.DataAccess
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Doctor>  Doctors { get; set; } 
        public DbSet<Appointment>  Appointments{ get; set; } 
        public DbSet<Specialization> Specializations { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.; Initial Catalog= HospitalTask516;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;");
        }
        
    }
}
