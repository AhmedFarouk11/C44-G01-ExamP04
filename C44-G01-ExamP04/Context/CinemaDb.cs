using C44_G01_ExamP04.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_ExamP04.Context
{
    public class CinemaDb: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        =>
            optionsBuilder.UseSqlServer("Server=.;Database=DVDLibraryDB;Trusted_Connection=True;TrustServerCertificate=True;");
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
            => modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());


        public DbSet<Member> Members { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<TapeDVD> TapeDVDs { get; set; }
        public DbSet<Rent> Rents { get; set; }
    }
}
