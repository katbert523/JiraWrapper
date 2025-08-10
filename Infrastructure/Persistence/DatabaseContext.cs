namespace JiraWrapper.Infrastructure.Persistence
{
    using Microsoft.EntityFrameworkCore;

    public class DatabaseContext : DbContext
    {
        public DbSet<Issue> Issues { get; private set; }

        public DbSet<IssueGroup> IssueGroups { get; private set; }

        /// <inheritdoc />
        protected DatabaseContext()
        {
        }

        /// <inheritdoc />
        public DatabaseContext(DbContextOptions options) : base(options)
        {
        }

        /// <inheritdoc />
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
