using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;
using Telegram.Bot;

namespace HamzaGames.Bot.Handlers.Orders;

public class RejectOrderWithoutNoteHandler : IBotCallbackHandler
{
    private readonly OrdersService _ordersService;

    public RejectOrderWithoutNoteHandler(OrdersService ordersService)
    {
        _ordersService = ordersService;
    }

    public bool CanHandle(string callbackData) =>
        callbackData?.StartsWith("RejectOrderWithoutNote_") ?? false;

    public async Task HandleAsync(BotContext context)
    {
        string data = context.CallbackData.Replace("RejectOrderWithoutNote_", "");
        string[] mess = data.Split('_');

        if (!int.TryParse(mess[0], out int orderId) ||
            !long.TryParse(mess[1], out long userTelegramId))
        {
            await context.BotClient.SendMessage(context.ChatId, "❌ Order data is invalid.");
            return;
        }

        await _ordersService.RejectOrder(context.ChatId, context.BotClient, orderId, userTelegramId, false);
    }
}