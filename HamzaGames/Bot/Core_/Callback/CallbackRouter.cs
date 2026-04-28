using Telegram.Bot;

namespace HamzaGames.Bot.Core_.Callback;

public class CallbackRouter
{
    private readonly IReadOnlyList<IBotCallbackHandler> _handlers;

    public CallbackRouter(IEnumerable<IBotCallbackHandler> handlers)
    {
        _handlers = handlers.ToList();
    }

    public async Task RouteAsync(BotContext context)
    {
        if (string.IsNullOrWhiteSpace(context.CallbackData))
            return;

        try
        {
            await context.BotClient.AnswerCallbackQuery(context.Update.CallbackQuery.Id);
        }
        catch { }

        var handler = _handlers.FirstOrDefault(h => h.CanHandle(context.CallbackData));

        if (handler == null)
        {
            await context.BotClient.SendMessage(
                context.ChatId,
                "⚠️ Unknown command.");
            return;
        }

        await handler.HandleAsync(context);
    }
}

 