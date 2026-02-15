using HamzaGames.Bot.Core_.Callback;
using HamzaGamesBusiness;
using Telegram.Bot;
using HamzaGames.Services;

namespace HamzaGames.Bot.Handlers.Admin;

public class SeeActiveMethodsHandler : IBotCallbackHandler
{
    public bool CanHandle(string callbackData) => callbackData == "See_Active_Methods";
    private readonly PaymentBotService _paymentService;

    public SeeActiveMethodsHandler(PaymentBotService paymentService)
    {
        _paymentService = paymentService;
    }
    public async Task HandleAsync(BotContext context)
    {
        _paymentService.See_Active_Methods(context.ChatId, context.BotClient);
    }
}