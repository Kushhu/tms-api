using Microsoft.EntityFrameworkCore;
using School.Data.Entities;
using School.Data.Models;

namespace School.DB.Context
{
    public class MasterContext : DbContext
    {
        private readonly IAppConfig? _appConfig;

        public MasterContext()
        {

        }

        public MasterContext(IAppConfig appConfig)
        {
            _appConfig = appConfig;
            Database.SetCommandTimeout(150000);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlServer(@"Server=KW-SERVER\SQLEXPRESS;Database=SchoolMaster;Integrated Security=false;User ID=sa;Password=School@123;TrustServerCertificate=True");
            optionsBuilder.UseSqlServer(_appConfig!.MasterConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

        }

        public DbSet<ErrorLog> ErrorLog { get; set; }
        public DbSet<RefreshToken> RefreshToken { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<Tenant> Tenant { get; set; }
    }
}