using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;
using Telegram.Bot;

namespace HamzaGames.Bot.Handlers.Admin;

public class ToggleActiveHandler : IBotCallbackHandler
{
    public bool CanHandle(string callbackData) => callbackData == "Toggle_Active";

    private readonly PaymentBotService _paymentService;

    public ToggleActiveHandler(PaymentBotService paymentService)
    {
        _paymentService = paymentService;
    }
    public async Task HandleAsync(BotContext context)
    {
        _paymentService.Toggle_Active(context.ChatId,context.BotClient);
    }
}