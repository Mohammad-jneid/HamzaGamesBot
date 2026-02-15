using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Controllers; // Assuming UserSession and UserState are here
using HamzaGames.Services;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace HamzaGames.Bot.Handlers.Admin;

public class AddPaymentMethodsHandler : IBotCallbackHandler
{
    public bool CanHandle(string callbackData) => callbackData == "Add_Methods";
    private readonly PaymentBotService _paymentService;

    public AddPaymentMethodsHandler(PaymentBotService paymentService)
    {
        _paymentService = paymentService;
    }
    public async Task HandleAsync(BotContext context)
    {
         var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
        session.CurrentState = UserState.AwaitingAddPaymentMethods;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);

        // Show payment method addition instructions
        await _paymentService. ShowAddPaymentMethodInstructions(context.ChatId, context.BotClient);
    }
      
}