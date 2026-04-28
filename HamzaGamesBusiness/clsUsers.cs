using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Threading.Tasks;
using HamzaGamesData;

namespace HamzaGamesBusiness
{
    public class clsUsers
    {
        clsUsersData _UsersData;
        public clsUsers(clsUsersData UsersData)
        {
            _UsersData = UsersData;
        }
        public   async Task<List<UserDTO>> GetAllAsync()
        {
            return await _UsersData.GetAllAsync();
        }
        public static async Task<long[]> Get_AdminsIDs()
        {
            return await clsUsersData.Get_AdminsIDs();
        }
        

        public   async Task<bool> Deposit(long telegramId, decimal Amount)
        {

            return await _UsersData.RenewBalance(telegramId, Amount);
        }

        public   async Task<bool> Withdraw(long telegramId, decimal Amount)
        {
            decimal currentBalance = await GetBalance(telegramId);

            if (currentBalance < Amount)
            {
                Console.WriteLine($"رصيد غير كافٍ. المستخدم: {telegramId}, الرصيد: {currentBalance}, المطلوب: {Amount}");
                return false;
            }

            decimal newBalance = currentBalance - Amount;

            bool withdrawalSuccess = await _UsersData.RenewBalance(telegramId, newBalance);
            return withdrawalSuccess;
        }

        public   async Task<UserDTO?> GetUserByTelegramIdAsync(long UserTelegrmID)
        {
            return await _UsersData.GetUserByTelegramIdAsync(UserTelegrmID);
        }

        public  async Task<bool> LoginAsync(long telegramId, string password)
        {
            return await _UsersData.LoginAsync(telegramId, password);
        }

        public   async Task<int> AddAsync(UserCreateDTO dto)
        {
            var exists = await _UsersData.IsUserExistsAsync(dto.TelegramId);
            if (exists)
            {
                throw new System.Exception("رقم تيليجرام مسجل بالفعل");
            }

            return await _UsersData.AddAsync(dto);
        }

        public   async Task<bool> UpdateAsync(UserUpdateDTO dto)
        {
            return await _UsersData.UpdateAsync(dto);
        }

        public   async Task<bool> DeleteAsync(long UserTelegrmID)
        {
            return await _UsersData.DeleteAsync(UserTelegrmID);
        }   

        public  async Task<bool> IsUserExistsAsync(long telegramId)
        {
            return await _UsersData.IsUserExistsAsync(telegramId);
        }

        // Additional convenience methods
        public async Task<bool> UpdateUsernameAsync(long UserTelegrmID, string username)
        {
            return await _UsersData.UpdateUsernameAsync(UserTelegrmID, username);
        }

        public static async Task<bool> UpdatePasswordAsync(long UserTelegrmID, string newPassword)
        {
            return await UpdatePasswordAsync(UserTelegrmID, newPassword);
        }

        public async Task<bool> UpdateRoleAsync(long UserTelegrmID, bool isAdmin)
        {
            return await _UsersData.UpdateRoleAsync(UserTelegrmID, isAdmin);
        }

        public   async Task<bool> UpdateBalanceIDAsync(long UserTelegrmID, decimal? balanceID)
        {
            return await _UsersData.UpdateBalanceIDAsync(UserTelegrmID, balanceID);
        }

        // New business methods
        public async Task<List<UserDTO>> FindUserByTelegramIdOrSearchUsername(string searchTerm)
        {
            return await _UsersData.FindUserByTelegramIdOrSearchUsername(searchTerm);
        }

        public async Task<int> GetUserCountAsync()
        {
            return await _UsersData.GetUserCountAsync();
        }

        public   async Task<decimal> GetBalance(long UserTelegramID)
        {
            return await _UsersData.GetBalance(UserTelegramID);
        }

        public async Task<int> GetUserIdBuTelegramID(long TelegramID)
        {
            return await _UsersData.GetUserIdBuTelegramID(TelegramID);
        }

        public async Task<List<UserDTO>> GetUsersByRoleAsync(bool isAdmin)
        {
            return await _UsersData.GetUsersDataByRoleAsync(isAdmin);
        }

        public   async Task<int> RegisterUserAsync(long telegramId, string username = null, string password = null)
        {
            var dto = new UserCreateDTO
            {
                TelegramId = telegramId,
                Username = username,
            };
            return await AddAsync(dto);
        }

        public   async Task<bool> AuthenticateAsync(long telegramId, string password)
        {
            var IsAuthorized = await LoginAsync(telegramId, password);
            if (!IsAuthorized)
                throw new System.Exception("رقم تيليجرام أو كلمة مرور غير صحيحة");

            return IsAuthorized;
        }

        public async Task<bool> ChangePasswordAsync(long UserTelegrmID, string currentPassword, string newPassword)
        {
            var user = await GetUserByTelegramIdAsync(UserTelegrmID);
            if (user == null || user.Password != currentPassword)
                return false;

            return await UpdatePasswordAsync(UserTelegrmID, newPassword);
        }

        public async Task<bool> IsAdminAsync(long UserTelegrmID)
        {
            var user = await GetUserByTelegramIdAsync(UserTelegrmID);
            return user?.Role == 1; // Assuming 1 means admin
        }


        public async Task<bool> HasBalanceAsync(long UserTelegrmID)
        {
            var user = await GetUserByTelegramIdAsync(UserTelegrmID);
            return user?.Balance != null && user.Balance > 0;
        }
    }
}