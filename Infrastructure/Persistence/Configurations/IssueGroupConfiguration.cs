namespace JiraWrapper.Infrastructure.Persistence.Configurations
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class IssueGroupConfiguration : IEntityTypeConfiguration<IssueGroup>
    {
        public void Configure(EntityTypeBuilder<IssueGroup> builder)
        {
            builder.ToTable("IssueGroups");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        }
    }
}
