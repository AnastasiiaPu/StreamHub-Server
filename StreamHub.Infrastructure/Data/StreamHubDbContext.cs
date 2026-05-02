using Microsoft.EntityFrameworkCore;
using StreamHub.Domain.Entities;
using System.Reflection;

namespace StreamHub.Infrastructure.Data
{
    public class StreamHubDbContext : DbContext
    {
        public StreamHubDbContext(DbContextOptions<StreamHubDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Channel> Channels => Set<Channel>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Subscription> Subscriptions => Set<Subscription>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
