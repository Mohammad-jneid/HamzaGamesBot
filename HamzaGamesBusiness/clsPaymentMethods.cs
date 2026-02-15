using System.Collections.Generic;
using System.Threading.Tasks;
using HamzaGamesData;

namespace HamzaGamesBusiness
{
    public class clsPaymentMethods
    {
        clsPaymentMethodsData _PaymentMethod;
        public clsPaymentMethods(clsPaymentMethodsData PaymentMethod)
        {
            _PaymentMethod = PaymentMethod;
        }
        public  async Task<List<PaymentMethodDTO>> GetAllAsync()
        {
            return await _PaymentMethod.GetAllAsync();
        }

        public   async Task<PaymentMethodDTO> GetByIdAsync(int methodId)
        {
            return await _PaymentMethod.GetByIdAsync(methodId);
        }

        public   async Task<PaymentMethodDTO> GetByNameAsync(string name)
        {
            return await _PaymentMethod.GetByNameAsync(name);
        }

        public   async Task<int> AddAsync(string name, string accountInfo, bool isActive = true)
        {
            return await _PaymentMethod.AddAsync(name, accountInfo);
        }
 
 
        public   async Task<bool> DeleteAsync(int methodId)
        {
            return await _PaymentMethod.DeleteAsync(methodId);
        }

        public   async Task<bool> ToggleActiveStatusAsync(int methodId, bool isActive)
        {
            return await _PaymentMethod.ToggleActiveStatusAsync(methodId, isActive);
        }


        public   async Task<List<PaymentMethodDTO>> GetActiveMethodsAsync()
        {
            return await _PaymentMethod.GetActiveMethodsAsync();
        }

        public   async Task<bool> EditInfoPayment(int methodId, string accountInfo)
        {
            return await _PaymentMethod .UpdateAccountInfoAsync(methodId, accountInfo);
        }

        public async Task<bool> RenewPrice(int methodId, decimal NewPrice)
        {
            return await _PaymentMethod.RenewPrice(methodId, NewPrice);
        }
        

        public   async Task<bool> IsNameUniqueAsync(string name, int? excludeMethodId = null)
        {
            var existingMethod = await GetByNameAsync(name);
            if (existingMethod == null)
                return true;

            // If we're updating an existing method, it's okay if it's the same method
            if (excludeMethodId.HasValue && existingMethod.paymentmethodid == excludeMethodId.Value)
                return true;

            return false;
        }
    }
}