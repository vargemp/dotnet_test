using MassTransit;

namespace MassTransitTest;

public class SendFollowUpEmailHandler(ILogger<SendFollowUpEmailHandler> logger) : IConsumer<SendFollowUpEmail>
{
    public async Task Consume(ConsumeContext<SendFollowUpEmail> context)
    {
        logger.LogInformation("SENDING FollowUp EMAIL");

        await context.Publish(new FollowUpEmailSent()
        {
            SubscriberId = context.Message.SubscriberId,
            Email = context.Message.Email
        });
    }
}
