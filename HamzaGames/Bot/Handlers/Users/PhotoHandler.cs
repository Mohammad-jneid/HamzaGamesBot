using HamzaGames.Bot;
using HamzaGames.Bot;
using HamzaGamesBot.Services;
using Telegram.Bot.Types;

namespace HamzaGames.Bot.Handlers;

public class PhotoHandler : IPhotoHandler
{
    private readonly UserService _usersService;

    public PhotoHandler(UserService usersService)
    {
        _usersService = usersService;
    }

    public bool CanHandle(string messageText) => false; // Not for text messages

    public async Task HandleAsync(BotContext context)
    {
        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);

        if (session.CurrentState == UserState.AwaitingToSendAmountOfDepositToTransfer)
        {
            int paymentMethodId = session.PaymentMethodID;
            int transactionId = session.TransactionID;

            await _usersService.HandlePhotoMessage(
                context.ChatId,
                context.BotClient,
                context.TelegramUserId,
                context.Message,
                paymentMethodId,
                transactionId
            );
        } 
    }
}