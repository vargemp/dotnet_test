using MassTransit;

namespace MassTransitTest;

public class NewsletterOnboardingSagaData : SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }
    public string CurrentState { get; set; }

    public Guid SubscriberId { get; set; }
    public string Email { get; set; } = String.Empty;
    public bool WelcomeEmailSent { get; set; }
    public bool FollowUpEmailSent { get; set; }
    public bool OnboardingCompleted { get; set; }
}

public class NewsletterOnboardingSaga : MassTransitStateMachine<NewsletterOnboardingSagaData>
{
    public State Welcoming { get; set; }
    public State FollowingUp { get; set; }
    public State Onboarding { get; set; }

    public Event<SubscriberCreated> SubscriberCreated { get; set; }
    public Event<WelcomeEmailSent> WelcomeEmailSent { get; set; }
    public Event<FollowUpEmailSent> FollowUpEmailSent { get; set; }
    // public Event<OnboardingCompleted> OnboardingCompleted { get; set; }

    public NewsletterOnboardingSaga()
    {
        InstanceState(x => x.CurrentState);

        Event(() => SubscriberCreated, e => e.CorrelateById(m => m.Message.SubscriberId));
        Event(() => WelcomeEmailSent, e => e.CorrelateById(m => m.Message.SubscriberId));
        Event(() => FollowUpEmailSent, e => e.CorrelateById(m => m.Message.SubscriberId));

        Initially(
            When(SubscriberCreated).Then(context =>
            {
                context.Saga.SubscriberId = context.Message.SubscriberId;
                context.Saga.Email = context.Message.Email;
            })
            .TransitionTo(Welcoming)
            .Publish(ctx => new SendWelcomeEmail(ctx.Message.SubscriberId, ctx.Message.Email))
        );

        During(Welcoming,
            When(WelcomeEmailSent).Then(ctx =>
            {
                ctx.Saga.WelcomeEmailSent = true;
            })
            .TransitionTo(FollowingUp)
            .Publish(ctx => new SendFollowUpEmail(ctx.Message.SubscriberId, ctx.Message.Email)));

        During(FollowingUp,
            When(FollowUpEmailSent).Then(ctx =>
            {
                ctx.Saga.FollowUpEmailSent = true;
                ctx.Saga.OnboardingCompleted = true;

            })
            .TransitionTo(Onboarding)
            .Publish(ctx => new OnboardingCompleted() { SubscriberId = ctx.Message.SubscriberId, Email = ctx.Message.Email })
            .Finalize());
    }
}