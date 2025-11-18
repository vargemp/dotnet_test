using MassTransit;

namespace MassTransitTest;

public class SendWelcomeEmailHandler(ILogger<SendWelcomeEmailHandler> logger) : IConsumer<SendWelcomeEmail>
{
    public async Task Consume(ConsumeContext<SendWelcomeEmail> context)
    {
        logger.LogInformation("SENDING WELCOME EMAIL");

        await context.Publish(new WelcomeEmailSent()
        {
            SubscriberId = context.Message.SubscriberId,
            Email = context.Message.Email
        });
    }
}
