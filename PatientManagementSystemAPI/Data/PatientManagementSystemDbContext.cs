using Microsoft.EntityFrameworkCore;
using PatientManagementSystemAPI.Models;

namespace PatientManagementSystemAPI.Data
{
    public class PatientManagementSystemDbContext : DbContext
    {
        public PatientManagementSystemDbContext(DbContextOptions<PatientManagementSystemDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<PatientVitals> PatientVitals { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PatientVitals>()
                .HasOne(pv => pv.Patient)
                .WithMany(p => p.PatientVital)
                .HasForeignKey(pv => pv.PatientId)
                .OnDelete(DeleteBehavior.Cascade);
        }
        //public DbSet<Vitals> Vitals { get; set; }
        //public DbSet<PatientDetail> PatientDetails { get; set; }
        //public DbSet<Visit> Visits { get; set; }
        //public DbSet<Diagnosis> Diagnoses { get; set; }
        //public DbSet<Complaint> Complaints { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    // One-to-many relationship
        //    modelBuilder.Entity<Patient>()
        //        .HasMany(p => p.VitalsRecords)
        //        .WithOne(v => v.Patient)
        //        .HasForeignKey(v => v.PatientId);
        //}
    }

}
