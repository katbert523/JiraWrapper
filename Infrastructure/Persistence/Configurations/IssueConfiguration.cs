namespace JiraWrapper.Infrastructure.Persistence.Configurations
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class IssueConfiguration : IEntityTypeConfiguration<Issue>
    {
        public void Configure(EntityTypeBuilder<Issue> builder)
        {
            builder.ToTable("Issues");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name).IsRequired().HasMaxLength(200);

            builder.Property(p => p.Status);

            builder.Property(p => p.JiraLink);

            builder.Property(p => p.ControlPoint);

            builder.Property(p => p.Comment);

            builder.Property(p => p.Executors);

            builder.HasOne(p => p.Group)
                   .WithMany(c => c.Issues)
                   .HasForeignKey(p => p.GroupId);
        }
    }
}
