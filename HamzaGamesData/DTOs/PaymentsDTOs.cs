using Telegram.Bot.Types;

namespace HamzaGamesData
{
    public class PaymentMethodDTO
    {
        public int paymentmethodid { get; set; }
        public string Name { get; set; }
        public string AccountInfo { get; set; }
         public decimal Price { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}