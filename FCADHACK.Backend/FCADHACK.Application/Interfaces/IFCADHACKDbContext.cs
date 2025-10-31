using Microsoft.EntityFrameworkCore;

namespace FCADHACK
{
    public interface IFCADHACKDbContext
    {
        public DbSet<Admin> Admins { get; set; }
        public DbSet<DataSource> DataSources { get; set; }
        public DbSet<FilteredMessage> FilteredMessageLog { get; set; }
        public DbSet<FiltrationRule> FiltrationRules { get; set; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
