using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;


namespace MedicalStaffManager.DAL
{
    // https://metanit.com/sharp/efcore/

    public class MedicalDbContext  : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public ApplicationContext() => Database.EnsureCreated();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=helloapp.db");
        }
    }

    public class ApplicationContext : DbContext
    {
        public DbSet <User> Users => Set<User>();
    }

    public class User
    {
        public int Id  { get; set; }
        public string? Name { get; set; }
        public int Age { get; set; }

    }
}
