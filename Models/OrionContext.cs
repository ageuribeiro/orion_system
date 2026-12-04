using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Text;

namespace OrionWinForms.Models
{
    public class OrionContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Profile> Profiles { get; set; }
        public DbSet<Gender> Genders { get; set; }
        public DbSet<Church> Churches { get; set; }
        public DbSet<Sector> Sectors { get; set; }
        public DbSet<State> States { get; set; }
        public DbSet<City> Cities { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(Connections.ConnectionString);
        }
    }
}
