using HamzaGames.Bot;
using HamzaGamesBusiness;
using HamzaGamesData;
using HamzaGamesData.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using nerderies.TelegramBotApi.DTOS;
using System;
using System.Text;
using System.Transactions;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace HamzaGames.Services
{
     public class TransactionsBotService 
    {
        clsUsers _User;
        clsTransactions _Transaction;
        clsPaymentMethods _PaymentMethods;
            public TransactionsBotService(clsUsers user,clsTransactions Transaction, clsPaymentMethods paymentMethods)
            {
            _Transaction = Transaction;
            _User = user;
            _PaymentMethods = paymentMethods;
        }

        public   async Task RejectingTransactionMessage(long chatId,BotContext context, long UserTelegramID, ITelegramBotClient botClient, string Message)
        {
            string formattedMessage = Message;
            if (chatId != context.GroupID)
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"Not allowd"
                );
                return;
            }
            await botClient.SendMessage(
                chatId: UserTelegramID,
                text: formattedMessage,
                parseMode: ParseMode.Html
            );
             await botClient.SendMessage(
                chatId,
                text: "تم إرسال الرسالة بنجاح",
                parseMode: ParseMode.Html
            );
        }
   
        public async Task<int> Deposit(long chatId, ITelegramBotClient botClient, int PaymentID, string Text)
        {
             
            try
            {

                if (!decimal.TryParse(Text, out decimal amount) || amount <= 0)
                {
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: "❌ مبلغ غير صالح. الرجاء إدخال رقم موجب صحيح."
                    );
                    return -1;
                }

                var paymentMethod = await _PaymentMethods.GetByIdAsync(PaymentID);

                if (paymentMethod == null || !paymentMethod.IsActive || paymentMethod.Price == 0)
                {
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: "❌ طريقة دفع غير صالحة أو غير مفعلة."
                    );
                    return -1;
                }
                if (paymentMethod.Price <= 0)
                {
                    await botClient.SendMessage(
                    chatId: chatId,
                    text: "❌ طريقة دفع غير صالحة أو غير مفعلة.");
                    return -1;
                }
                decimal AmountToDollar;
                if (paymentMethod.Price > 1)
                {
                    AmountToDollar = amount / paymentMethod.Price;
                }
                else
                {
                    AmountToDollar = amount * paymentMethod.Price;
                }

                int TransID;

                TransID = await PerformDeposit(chatId, botClient, paymentMethod.Price, PaymentID, amount);

                string confirmationMessage = $"💰 *تأكيد عملية الإيداع*\n\n" +
                                             $"🔹 المبلغ: {amount:F2}\n" +
                                             $"🔹 المبلغ بالدولار: {AmountToDollar:F2}\n" +
                                             $"🔹 طريقة الدفع: {paymentMethod.Name}\n" +
                                             $"🔹 معلومات الحساب: {paymentMethod.AccountInfo}\n\n" +
                                             $"📸 الرجاء إرسال لقطة شاشة للتحويل\n" +
                                             $"سيتم شحن حسابك بـ ${AmountToDollar:F2}\n" +
                                             $"سيتم إعلامك عند تأكيد عملية الشحن ✅";
                await botClient.SendMessage(
                    chatId: chatId,
                    text: confirmationMessage,
                    parseMode: Telegram.Bot.Types.Enums.ParseMode.Markdown
                ); return TransID;

            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Deposit error: {ex.Message}");
                await botClient.SendMessage(
                    chatId: chatId,
                    text: "❌ حدث خطأ أثناء الإيداع. الرجاء المحاولة مرة أخرى."
                ); return -1;
            }
        }

        public async Task RejectDeposit(long chatId,BotContext context, ITelegramBotClient botClient, long UserTelegramID, string TransactionID, bool RejecrtWithMessage = false)
        {
            if (chatId != context.GroupID)
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"Not allowd"
                );
                return;
            }
            try
            {
                if (string.IsNullOrWhiteSpace(TransactionID))
                {
                    await botClient.SendMessage(chatId, "❌ معرف العملية فارغ");
                    return;
                }

                // 2. Parse IDs
                if (!int.TryParse(TransactionID, out int transactionId) || transactionId <= 0)
                {
                    await botClient.SendMessage(chatId, $"❌ معرف العملية غير صالح: {TransactionID}");
                    return;
                }

                // 3. Check current transaction status
                enTransactionStatus currentStatus = (enTransactionStatus) await _Transaction.CheckTransactonComfirm(transactionId);

                if (currentStatus == enTransactionStatus.Canceled)
                {
                    await botClient.SendMessage(chatId, "⚠️ هذه العملية ملغية بالفعل");
                    return;
                }

                if (currentStatus == enTransactionStatus.Done)
                {
                    await botClient.SendMessage(chatId, "❌ لا يمكن رفض عملية تم إكمالها بالفعل");
                    return;
                }

                // 4. Get transaction details for messaging
                var transaction = await _Transaction.GetByIdAsync(transactionId);
                if (transaction == null)
                {
                    await botClient.SendMessage(chatId, $"❌ لم يتم العثور على العملية: {transactionId}");
                    return;
                }

                bool statusUpdated = await _Transaction.UpdateTransationStatusAsync(transactionId, enTransactionStatus.Canceled);
                if (!statusUpdated)
                {
                    await botClient.SendMessage(chatId, "❌ فشل في رفض العملية");
                    return;
                }

                string adminMessage = $"اكتب الرسالة التي تريد إرسالها للمستخدم";

                // Send to admin
                if (RejecrtWithMessage)
                    await botClient.SendMessage(chatId, adminMessage, parseMode: ParseMode.Html);
                else
                    await botClient.SendMessage(chatId, "تم رفض العملية", parseMode: ParseMode.Html);

                if (!RejecrtWithMessage)
                    await botClient.SendMessage(UserTelegramID,
                        "تم رفض الطلب، راجع معلومات التحويل"
                        , parseMode: ParseMode.Html);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"RejectDeposit Error: {ex}");
                await botClient.SendMessage(chatId, $"❌ خطأ في رفض الإيداع: {ex.Message}");
            }
        }

        public   async Task ListOfTransaction(long chatId, ITelegramBotClient botClient, int LastDays)
        {
            bool isAdmin = await _User.IsAdminAsync(chatId);
            if (!isAdmin)
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"Not allowd"
                );
                return;
            }
            try
            {
                List<TransactionDTO> transactions = await _Transaction.GetAllAsync(LastDays);

                if (transactions == null || transactions.Count == 0)
                {
                    await botClient.SendMessage(chatId, "📭 لم يتم العثور على عمليات.");
                    return;
                }

                // Send summary first
                decimal totalAmount = transactions.Sum(t => t.Amount);
                decimal totalPrice = transactions.Sum(t => t.TransactionPrice);

                string summary = $"<b>📊 ملخص العمليات</b>\n" +
                                $"📈 إجمالي العمليات: {transactions.Count}\n" +
                                $"💰 إجمالي المبلغ: ${totalAmount:N2}\n" +
                                $"💵 إجمالي السعر: ${totalPrice:N2}\n\n";

                await botClient.SendMessage(chatId, summary, parseMode: ParseMode.Html);

                // Send transactions in batches (Telegram has 4096 char limit)
                var messageBuilder = new StringBuilder();
                messageBuilder.AppendLine("<b>📋 قائمة العمليات:</b>\n");

                foreach (var transaction in transactions.OrderByDescending(t => t.CreatedAt).Take(50)) // Limit to 50
                {
                    string transactionText =
                        $"🆔 <b>المعرف:</b> <code>{transaction.TransactionID}</code>\n" +
                        $"👤 <b>معرف المستخدم:</b> <code>{transaction.UserId}</code>\n" +
                        $"💰 <b>المبلغ:</b> ${transaction.Amount:N2}\n" +
                        $"💵 <b>السعر:</b> ${transaction.TransactionPrice:N2}\n" +
                        $"📊 <b>الحالة:</b> {GetStatusText(transaction.Status)}\n" +
                        $"🔄 <b>النوع:</b> {(transaction.TransactionType ? "➕ إيداع" : "➖ سحب")}\n" +
                        $"📅 <b>التاريخ:</b> {transaction.CreatedAt:yyyy-MM-dd HH:mm}\n" +
                        $"────────────\n";

                    // Check if adding this transaction would exceed Telegram's limit
                    if (messageBuilder.Length + transactionText.Length > 4000)
                    {
                        await botClient.SendMessage(chatId, messageBuilder.ToString(), parseMode: ParseMode.Html);
                        messageBuilder.Clear();
                        messageBuilder.AppendLine("<b>📋 قائمة العمليات (استمرار):</b>\n");
                    }

                    messageBuilder.AppendLine(transactionText);
                }

                // Send remaining transactions
                if (messageBuilder.Length > 0)
                {
                    await botClient.SendMessage(chatId, messageBuilder.ToString(), parseMode: ParseMode.Html);
                }
            }
            catch (Exception ex)
            {
                await botClient.SendMessage(chatId, "❌ خطأ في تحميل العمليات.");
                Console.WriteLine($"Error in ListOfTransaction: {ex.Message}");
            }
        }

        private   string GetStatusText(byte status)
        {
            enTransactionStatus enStatus = (enTransactionStatus)status;
            return enStatus switch
            {
                enTransactionStatus.Done => "✅ مكتمل",
                enTransactionStatus.Pending => "⏳ قيد الانتظار",
                enTransactionStatus.Canceled => "❌ فاشل",
            };
        }

        public   async Task ShowInstructionToSendMoney(long chatId, ITelegramBotClient botClient, int paymentId)
        {
           
            try
            {
                // Get payment method details
                var paymentMethod = await _PaymentMethods.GetByIdAsync(paymentId);

                if (paymentMethod == null || !paymentMethod.IsActive)
                {
                    await botClient.SendMessage(chatId, "❌ طريقة الدفع غير متاحة.");
                    return;
                }
                // Show payment name and ask for amount
                string instructionMessage =
                    $"💰 **طريقة الدفع:** {paymentMethod.Name}\n" +
                    (paymentMethod.Price < 1 ?
                    $"💵 **:** 1 {paymentMethod.Name} = {paymentMethod.Price}$\n" :
                    $"💵 **:** {paymentMethod.Price} {paymentMethod.Name} = 1$\n") +
                    $"💳 **تفاصيل الحساب:**\n{paymentMethod.AccountInfo}\n\n" +
                    "📥 **أدخل المبلغ:** (مثال: 1000 أو 500.50)";
 
                await botClient.SendMessage(
                    chatId: chatId,
                    text: instructionMessage,
                    parseMode: ParseMode.Markdown
                );
            }
            catch (Exception ex)
            {
                await botClient.SendMessage(chatId, "❌ خطأ في عرض التعليمات.");
                Console.Error.WriteLine($"ShowInstruction error: {ex.Message}");
            }
        }

        public async Task ConfirmDeposit(long chatId, BotContext context,ITelegramBotClient botClient, string UserTelegramID, string TransactionID)
        {
            if (chatId !=  context.GroupID)
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"Not allowd"
                );
                return;
            }
            try
                {
                if (string.IsNullOrWhiteSpace(UserTelegramID))
                {
                    await botClient.SendMessage(chatId, "❌ معرف المستخدم فارغ");
                    return;
                }

                if (string.IsNullOrWhiteSpace(TransactionID))
                {
                    await botClient.SendMessage(chatId, "❌ رقم العملية فارغ");
                    return;
                }

                // 2. Parse IDs with better error messages
                if (!int.TryParse(TransactionID, out int transactionId) || transactionId <= 0)
                {
                    await botClient.SendMessage(chatId, $"❌ رقم العملية غير صالح: {TransactionID}");
                    return;
                }

                if (!long.TryParse(UserTelegramID, out long userTelegramId) || userTelegramId <= 0)
                {
                    await botClient.SendMessage(chatId, $"❌ معرف المستخدم غير صالح: {UserTelegramID}");
                    return;
                }

                // 3. Check transaction status once and store result
                byte currentStatus = await _Transaction.CheckTransactonComfirm(transactionId);

                if (currentStatus == (byte)enTransactionStatus.Done)
                {
                    await botClient.SendMessage(chatId, "⚠️ تم تأكيد هذه العملية مسبقاً");
                    return;
                }

                if (currentStatus == (byte)enTransactionStatus.Canceled)
                {
                    await botClient.SendMessage(chatId, "❌ هذه العملية ملغية ولا يمكن تأكيدها");
                    return;
                }

                var transaction = await _Transaction.GetByIdAsync(transactionId);

                if (transaction == null)
                {
                    await botClient.SendMessage(chatId, $"❌ لم يتم العثور على العملية: {transactionId}");
                    return;
                }

                if (transaction.Amount <= 0)
                {
                    await botClient.SendMessage(chatId, "❌ مبلغ العملية غير صالح");
                    return;
                }

                if (transaction.TransactionPrice <= 0)
                {
                    await botClient.SendMessage(chatId, "❌ سعر الصرف غير صالح");
                    return;
                }


                decimal AmountToDollar = transaction.TransactionPrice > 1
                    ? transaction.Amount / transaction.TransactionPrice
                    : transaction.Amount * transaction.TransactionPrice;
                 
                if (AmountToDollar <= 0)
                {
                    await botClient.SendMessage(chatId, "❌ المبلغ المحسوب غير صالح");
                    return;
                }

                // 7. Update transaction status
                bool statusUpdated = await _Transaction.UpdateTransationStatusAsync(transactionId, enTransactionStatus.Done);
                if (!statusUpdated)
                {
                    await botClient.SendMessage(chatId, "❌ فشل في تحديث حالة العملية");
                    return;
                }

                // 8. Get current balance and update
                decimal currentBalance = await _User.GetBalance(userTelegramId);
                decimal newBalance = currentBalance + AmountToDollar;

                bool balanceUpdated = await _User.Deposit(userTelegramId, newBalance);
                if (!balanceUpdated)
                {
                    // Rollback transaction status if balance update fails
                    await _Transaction.UpdateTransationStatusAsync(transactionId, enTransactionStatus.Pending);
                    await botClient.SendMessage(chatId, "❌ فشل في تحديث رصيد المستخدم");
                    return;
                }

                // 9. Send success notifications
                string userMessage = $"✅ *تم تأكيد عملية الإيداع!*\n\n" +
                                     $"🔢 رقم العملية: <code>{transactionId}</code>\n" +
                                     $"💰 المبلغ المضاف: {AmountToDollar:F2}$\n" +
                                     $"💳 رصيدك السابق: {currentBalance:F2}$\n" +
                                     $"💳 رصيدك الحالي: {newBalance:F2}$\n\n" +
                                     $"شكراً لاستخدامك خدماتنا! 🎉";

                string adminMessage = $"✅ *تم تأكيد الإيداع بنجاح!*\n\n" +
                                      $"👤 المستخدم: <code>{userTelegramId}</code>\n" +
                                      $"🔢 رقم العملية: <code>{transactionId}</code>\n" +
                                      $"💰 المبلغ الأصلي: {transaction.Amount:F2}\n" +
                                      $"💱 سعر الصرف: {transaction.TransactionPrice:F2}\n" +
                                      $"💰 المبلغ المضاف: {AmountToDollar:F2}$\n" +
                                     $"💳 الرصيد السابق: {currentBalance:F2}$\n" +
                                      $"💳 الرصيد الجديد: {newBalance:F2}$\n" +
                                      $"📅 التاريخ: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";

                // Send to user
                await botClient.SendMessage(userTelegramId, userMessage, parseMode: ParseMode.Html);

                // Send to admin
                await botClient.SendMessage(chatId, adminMessage, parseMode: ParseMode.Html);
            }
            catch (Exception ex)
            {
                // Log the full exception for debugging
                Console.WriteLine($"ConfirmDeposit Error: {ex}");

                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"❌ خطأ في تأكيد الإيداع: {ex.Message}"
                );
            }
        }

        private async Task<int> PerformDeposit(long chatId, ITelegramBotClient botClient, decimal TranPrice, int PayID, decimal Amount)
        {
            TransactionCreateDTO transaction = new TransactionCreateDTO
            {
                UserId = await _User.GetUserIdBuTelegramID(chatId),
                Amount = Amount,
                Status = (byte)enTransactionStatus.Pending,
                PaymentMethodID = PayID,
                TransactionPrice = TranPrice,
                TransactionType = true
            };

            var transactionId = await _Transaction.AddAsync(transaction);
            if (transactionId <= 0)
                throw new Exception("فشل في إنشاء العملية");
            return transactionId;
        }
    }
}