using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;
using Telegram.Bot;

namespace HamzaGames.Bot.Handlers.Order;

public class ConfirmOrderHandler : IBotCallbackHandler
{
    private readonly OrdersService _ordersService;

    public ConfirmOrderHandler(OrdersService ordersService)
    {
        _ordersService = ordersService;
    }

    public bool CanHandle(string callbackData) =>
        callbackData?.StartsWith("ConfirmOrder_") ?? false;

    public async Task HandleAsync(BotContext context)
    {
        string data = context.CallbackData.Replace("ConfirmOrder_", "");
        string[] mess = data.Split('_');

        if (!int.TryParse(mess[0], out int orderId) ||
            !long.TryParse(mess[1], out long userTelegramId))
        {
            await context.BotClient.SendMessage(context.ChatId, "❌ Order data is invalid.");
            return;
        }

        await _ordersService.ConfirmOrder(context.ChatId, context.BotClient, orderId, userTelegramId);
    }
}