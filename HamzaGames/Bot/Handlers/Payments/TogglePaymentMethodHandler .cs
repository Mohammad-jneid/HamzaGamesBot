using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;

public class TogglePaymentMethodHandler : IBotCallbackHandler
{
    private readonly PaymentBotService _paymentService;

    public TogglePaymentMethodHandler(PaymentBotService paymentService)
    {
        _paymentService = paymentService;
    }

    public bool CanHandle(string callbackData) =>
        callbackData?.StartsWith("toggle_method_") ?? false;

    public async Task HandleAsync(BotContext context)
    {
        string methodId = context.CallbackData.Replace("toggle_method_", "");
        await _paymentService.TogglePaymentMethod(context.ChatId, context.BotClient, methodId);
    }
}