using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

public enum UserState { None, AwaitingGetUserByID ,AwaitingAddPaymentMethods, AwaitingToAddPackage, AwaitingEditPackage,
    AwaitingEditInfoMethods , AwaitingToSendOrderRejectingMessageToUser,AwaitingToDeleteGame, AwaitingToSendTheAmountOfDepositToCheck, AwaitingToSendAmountOfDepositToTransfer,AwaitingToGetPackagesByGameID, AwaitingToDeletePacke
        , AwaitingAddGame, AwaitingEditGame, AwaitingToVerifyNumber, AwaitingToSendToAllUser, AwaitingToRenewPaymentMethod,AwaitingToggleGameActive, AwaitingRejectingMessage, AwaitingToAddOrderToPedding
}

 
public class UserSession
{
    public UserState CurrentState { get; set; } = UserState.None;
     public int PaymentMethodID { get; set; } 
    public long UserIDToSendByAdmin { get; set; }
    public int TransactionID { get; set; }
    public Dictionary<string, string> Data { get; set; } = new();
}

public class BotStateManager(IDistributedCache cache)
{
    private string GetKey(long TelegramID) => $"bot_session{TelegramID}";

    public async Task<UserSession> GetSessionAsync(long TelegramID)
    {
        var val = await cache.GetStringAsync(GetKey(TelegramID));
        return val == null ? new UserSession() : JsonSerializer.Deserialize<UserSession>(val);
    }

    public async Task SaveSessionAsync(long TelegramID, UserSession session)
    {
        var json = JsonSerializer.Serialize(session);
        await cache.SetStringAsync(GetKey(TelegramID), json, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
        });
    }

    public async Task ClearAsync(long TelegramID) => await cache.RemoveAsync(GetKey(TelegramID));
}
