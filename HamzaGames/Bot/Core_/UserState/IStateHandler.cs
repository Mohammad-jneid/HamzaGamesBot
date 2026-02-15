using HamzaGames.Bot;

public interface IStateHandler
{
    bool CanHandle(UserState state);
    Task HandleAsync(BotContext context, UserSession session, string messageText);
}