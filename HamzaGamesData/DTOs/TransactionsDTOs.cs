namespace HamzaGamesData.DTOs
{
    public class TransactionDTO
    {
        public int TransactionID { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public byte Status { get; set; }
        public decimal TransactionPrice { get; set; }
        public int PaymentMethodID { get; set; }
        public bool TransactionType { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TransactionCreateDTO
    {
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public byte Status { get; set; }
        public int PaymentMethodID { get; set; }
        public decimal TransactionPrice { get; set; }
        public bool TransactionType { get; set; }
    }

    public class TransactionUpdateDTO
    {
        public int TransactionID { get; set; }
        public byte Status { get; set; }
    }
}