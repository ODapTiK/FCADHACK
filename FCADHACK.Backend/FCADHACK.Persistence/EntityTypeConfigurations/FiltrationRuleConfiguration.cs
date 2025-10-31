using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FCADHACK
{
    public class FiltrationRuleConfiguration : IEntityTypeConfiguration<FiltrationRule>
    {
        public void Configure(EntityTypeBuilder<FiltrationRule> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => x.Id).IsUnique();
            builder.HasAlternateKey(x => x.Name);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(150);
            builder.Property(x => x.FiltrationType).IsRequired().HasMaxLength(100);
            builder.Property(x => x.RegularExpression).IsRequired().HasMaxLength(500);
            builder.Property(x => x.IsActive).IsRequired();
        }
    }
}
