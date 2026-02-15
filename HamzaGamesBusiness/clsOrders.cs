using System.Collections.Generic;
using System.Security.Cryptography.Pkcs;
using System.Threading.Tasks;
using HamzaGamesData;
using HamzaGamesData.DTOs;

namespace HamzaGamesBusiness
{
    public class clsOrders
    {
        clsOrdersData _Orders;
        public clsOrders(clsOrdersData ordersData)
        {
            _Orders = ordersData;
        }
        public   async Task<List<OrderDTO>> GetAllAsync()
        {
            return await _Orders.GetAllAsync();
        }

        public async Task<OrderDTO> GetByIdAsync(int orderId)
        {
            return await _Orders.GetByIdAsync(orderId);
        }
         

        public async Task<OrderDTO> GetLastOrderByUserID(int userId)
        {
            return await _Orders.GetLastOrderByUserID(userId);
        }

        
        public async Task<List<OrderDTO>> GetByStatusAsync(byte status)
        {
            return await _Orders.GetByStatusAsync(status);
        }

        public async Task<List<OrderDTO>> GetByPackageIdAsync(int packageId)
        {
            return await _Orders.GetByPackageIdAsync(packageId);
        }

        public async Task<int> AddAsync(OrderCreateDTO dto)
        {
            return await _Orders.AddAsync(dto);
        }

        public async Task<bool> UpdateAsync(OrderUpdateDTO dto)
        {
            return await _Orders.UpdateAsync(dto);
        }
          

        public   async Task<bool> UpdateStatusAsync(int orderId, enOrdersStatus status)
        {
            byte   statusByte = (byte)status;
            return await _Orders.UpdateStatusAsync(orderId, statusByte);
        }

        public async Task<bool> DeleteAsync(int orderId)
        {
            return await _Orders.DeleteAsync(orderId);
        }

        public   async Task<int> GetCountByStatusAsync(byte status)
        {
            return await _Orders.GetCountByStatusAsync(status);
        }

        public async Task<int> GetUserOrderCountAsync(int userId)
        {
            return await _Orders.GetUserOrderCountAsync(userId);
        }

         public   async Task<bool> MarkAsCompletedAsync(int orderId)
        {
             return await UpdateStatusAsync(orderId, enOrdersStatus.Done);
        }

        public async Task<bool> MarkAsRejectAsync(int orderId)
        {
             return await UpdateStatusAsync(orderId, enOrdersStatus.Canceled);
        }

        public async Task<bool> MarkAsPendingAsync(int orderId )
        {
             return await UpdateStatusAsync(orderId , enOrdersStatus .Pending);
        }
         
        public async Task<int> GetCompletedCountAsync(enTransactionStatus  status)
        {
            // Assuming status code 1 means "Completed"
            return await GetCountByStatusAsync((byte)status);
        }
    }
}