using System;
using Microsoft.EntityFrameworkCore;

namespace MassTransitTest;

public class AppDbContext : DbContext
{
    public DbSet<Subscriber> Subscribers => Set<Subscriber>();

    public DbSet<NewsletterOnboardingSagaData> SagaData => Set<NewsletterOnboardingSagaData>();


    public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NewsletterOnboardingSagaData>().HasKey(s => s.CorrelationId);

    }
}
