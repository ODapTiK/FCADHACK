

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FCADHACK
{
    public class FilteredMessageConfiguration : IEntityTypeConfiguration<FilteredMessage>
    {
        public void Configure(EntityTypeBuilder<FilteredMessage> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => x.Id).IsUnique();
            builder.Property(x => x.UserId).IsRequired();
            builder.Property(x => x.SupportLevel).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Message).IsRequired();
            builder.Property(x => x.AdditionDateTime).IsRequired();
            builder.Property(x => x.Email).IsRequired().HasMaxLength(1000);
            builder.Property(x => x.Login).IsRequired().HasMaxLength(1000);
            builder.Property(x => x.Endpoint).IsRequired();
        }
    }
}
