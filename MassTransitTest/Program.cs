using Microsoft.EntityFrameworkCore;
using MassTransit;
using Microsoft.AspNetCore.Mvc;

namespace MassTransitTest;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=app.db"));

        builder.Services.AddMassTransit(busConfigurator =>
        {
            busConfigurator.SetKebabCaseEndpointNameFormatter();

            busConfigurator.AddConsumers(typeof(Program).Assembly);

            busConfigurator.AddSagaStateMachine<NewsletterOnboardingSaga, NewsletterOnboardingSagaData>()
            .EntityFrameworkRepository(r =>
            {
                r.ExistingDbContext<AppDbContext>();
                r.UseSqlite();
            });

            busConfigurator.UsingInMemory((ctx, cfg) =>
            {
                cfg.ConfigureEndpoints(ctx);
            });

            // busConfigurator.AddInMemoryInboxOutbox();
        });

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
        }

        app.MapPost("/", async ([FromBody] string email, IBus bus) =>
        {
            await bus.Publish(new SubscribeToNewsletter(email));

            return Results.Accepted();
        });

        app.Run();
    }
}
