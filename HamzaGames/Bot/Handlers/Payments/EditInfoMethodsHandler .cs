using HamzaGames.Bot.Core_.Callback;
using Telegram.Bot;
using HamzaGames.Services;

namespace HamzaGames.Bot.Handlers.Admin;

public class EditInfoMethodsHandler : IBotCallbackHandler
{
    public bool CanHandle(string callbackData) => callbackData == "ListPaymentMethodToEdit";
    private readonly PaymentBotService _paymentService;

    public EditInfoMethodsHandler(PaymentBotService paymentService)
    {
        _paymentService = paymentService;
    }
    public async Task HandleAsync(BotContext context)
    {
        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
         await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);

        _paymentService.Edit_Info_Payment(context.ChatId,context.BotClient); 
    }
}