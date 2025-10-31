using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FCADHACK
{
    public class FCADHACKDbContext : DbContext, IFCADHACKDbContext
    {
        private readonly IConfiguration _configuration;

        public FCADHACKDbContext(IConfiguration configuration) => _configuration = configuration;

        public DbSet<Admin> Admins { get; set; }
        public DbSet<DataSource> DataSources { get; set; }
        public DbSet<FilteredMessage> FilteredMessageLog { get; set; }
        public DbSet<FiltrationRule> FiltrationRules { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(_configuration.GetConnectionString("Database"));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new AdminConfiguration());
            modelBuilder.ApplyConfiguration(new DataSourceConfiguration());
            modelBuilder.ApplyConfiguration(new FilteredMessageConfiguration());
            modelBuilder.ApplyConfiguration(new FiltrationRuleConfiguration());
            base.OnModelCreating(modelBuilder);
        } 
    }
}
