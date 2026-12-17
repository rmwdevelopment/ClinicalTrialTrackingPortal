using ClinicalTrialTrackingPortal.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicalTrialTrackingPortal.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Patient> Patients => Set<Patient>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed dates
            var seeded = new DateTime(2026, 1, 1);
            modelBuilder.Entity<Patient>().HasData(
                new Patient { PatientId = "P-001", FirstName = "Jordan", LastName = "Parker", Email = "jordan@example.com", Phone = "555-555-6666", Trial = "Asthma Study", Status = "Enrolled", CreatedDate = seeded },
                new Patient { PatientId = "P-002", FirstName = "Maria", LastName = "Lopez", Email = "maria@example.com", Phone = "222-888-9999", Trial = "Diabetes Study", Status = "Screening", CreatedDate = seeded });
        }
    }
}