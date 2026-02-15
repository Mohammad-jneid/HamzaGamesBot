using HamzaGames.Bot;
using HamzaGames.Bot;
using HamzaGames.Services;

public class AddOrderWithPackageIDHandler : IMessageHandler
{
    private readonly OrdersService _ordersService;

    public AddOrderWithPackageIDHandler(OrdersService ordersService)
    {
        _ordersService = ordersService;
    }

    public bool CanHandle(string messageText) =>
        messageText?.StartsWith("/start AddOrderWithPackageID_", StringComparison.OrdinalIgnoreCase) ?? false;

    public async Task HandleAsync(BotContext context)
    {
        string payload = context.MessageText.Substring(7); // Remove "/start "

        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
        session.CurrentState = UserState.AwaitingToAddOrderToPedding;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);

        await _ordersService.AddOrder(context.ChatId, context.BotClient, payload);
    }
}