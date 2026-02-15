using HamzaGames.Bot;
using HamzaGames.Bot;
using HamzaGames.Services;

public class AwaitingAddPaymentMethodsHandler : IStateHandler
{
    private readonly PaymentBotService _paymentService;

    public AwaitingAddPaymentMethodsHandler(PaymentBotService paymentService)
    {
        _paymentService = paymentService;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingAddPaymentMethods;

    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
        await _paymentService.AddPaymentMethod(context.ChatId, context.BotClient, messageText);
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }
}