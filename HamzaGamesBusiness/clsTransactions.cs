using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HamzaGamesData;
using HamzaGamesData.DTOs;

namespace HamzaGamesBusiness
{
    public class clsTransactions
    {
        clsTransactionsData _Transaction;
        public clsTransactions(clsTransactionsData Transaction)
        {
             _Transaction = Transaction;
        }

        public   async Task<List<TransactionDTO>> GetAllAsync(int? LastDays = null)
        {
            return await _Transaction.GetAllAsync(LastDays);
        }

        public   async Task<TransactionDTO> GetByIdAsync(int transactionId)
        {
            return await _Transaction.GetByIdAsync(transactionId);
        }

        public async Task<List<TransactionDTO>> GetByUserIdAsync(int userId)
        {
            return await _Transaction.GetByUserIdAsync(userId);
        }

        public async Task<List<TransactionDTO>> GetByStatusAsync(byte status)
        {
            return await _Transaction.GetByStatusAsync(status);
        }

        public async Task<List<TransactionDTO>> GetByPaymentMethodAsync(int paymentMethodId)
        {
            return await _Transaction.GetByPaymentMethodAsync(paymentMethodId);
        }

        public async Task<int> AddAsync(TransactionCreateDTO dto)
        {
            return await _Transaction.AddAsync(dto);
        }

        public async Task<bool> UpdateAsync(TransactionUpdateDTO dto)
        {
            return await _Transaction.UpdateAsync(dto);
        }

         

        public async Task<bool> DeleteAsync(int transactionId)
        {
            return await _Transaction.DeleteAsync(transactionId);
        }
         

        public async Task<decimal> GetUserTotalWithdrawalsAsync(int userId)
        {
            return await _Transaction.GetUserTotalWithdrawalsAsync(userId);
        }

        public async Task<decimal> GetUserTotalByPaymentMethodAsync(int userId, int paymentMethodId, bool? transactionType = null)
        {
            return await _Transaction.GetUserTotalByPaymentMethodAsync(userId, paymentMethodId, transactionType);
        }

        public   async Task<int> GetPendingCountAsync()
        {
            return await _Transaction.GetPendingCountAsync();
        }

        public async Task<int> GetPendingCountByUserAsync(int userId)
        {
            return await _Transaction.GetPendingCountByUserAsync(userId);
        }
         

        // Convenience methods for common operations
        public async Task<bool> UpdateTransationStatusAsync(int transactionId , enTransactionStatus TransStatus)
        {
            return await _Transaction.UpdateStatusAsync(transactionId, (byte  )TransStatus);
             
        }
         


        public async Task<byte> CheckTransactonComfirm(int transactionId)
        {
            return await _Transaction.CheckTransactonComfirm(transactionId);
        }
         
         
    }
}