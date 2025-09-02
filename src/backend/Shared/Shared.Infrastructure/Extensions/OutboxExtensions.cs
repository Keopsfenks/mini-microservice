using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure.Outbox;

namespace Shared.Infrastructure.Extensions;

public static class OutboxExtensions
{
    public static IServiceCollection AddOutbox<TDbContext>(this IServiceCollection services) 
        where TDbContext : DbContext
    {
        services.AddScoped<IOutboxService, OutboxService<TDbContext>>();
        services.AddHostedService<OutboxProcessor>();
        
        return services;
    }

    public static void ConfigureOutbox(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OutboxMessage>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Type).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Content).IsRequired();
            entity.Property(e => e.OccurredOn).IsRequired();
            entity.Property(e => e.CorrelationId).IsRequired();
            entity.HasIndex(e => new { e.ProcessedOn, e.OccurredOn });
            entity.HasIndex(e => e.CorrelationId);
        });
    }
}
