namespace HamzaGamesData.DTOs
{
    public class OrderDTO
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public string AdminNotes { get; set; }
        public string OrderDetails { get; set; }
        public byte Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DoneAt { get; set; }
        public int PackageID { get; set; }
    }

    public class OrderCreateDTO
    {
        public int UserId { get; set; }
        public string AdminNotes { get; set; }
        public int PackageID { get; set; }
        public byte status { get; set; }
    }

    public class OrderUpdateDTO
    {
        public int OrderId { get; set; }

        public int UserID { get; set; }
        public string AdminNotes { get; set; }
        public string OrderDetails { get; set; }
        
        public byte Status { get; set; }
         public DateTime? DoneAt { get; set; }

    }
}