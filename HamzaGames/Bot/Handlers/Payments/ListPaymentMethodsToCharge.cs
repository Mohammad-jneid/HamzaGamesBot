using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Controllers; // Assuming UserSession and UserState are here
using HamzaGames.Services;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using nerderies.TelegramBotApi.DTOS;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace HamzaGames.Bot.Handlers.Admin;

public class ListPaymentMethodsToCharge : IBotCallbackHandler
{
    public ListPaymentMethodsToCharge(PaymentBotService paymentService)
    {
        _paymentService = paymentService;
    }
    public bool CanHandle(string callbackData) => callbackData == "ListPaymentMethodsToCharge";
    private readonly PaymentBotService _paymentService;

    public async Task HandleAsync(BotContext context)
    {
        await _paymentService.See_Payment_Methods(context.ChatId, context.BotClient, true);
         
    }
      
}