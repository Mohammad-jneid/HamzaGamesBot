namespace HamzaGamesData.DTOs
{
    public class PackageDTO
    {
        public int PackageID { get; set; }
        public string PackageName { get; set; }
        public decimal PackagePrice { get; set; }
        public int GameID { get; set; }
        public decimal PackageAmount { get; set; }
    }
    public class UpdatePackageDTO
    { 
        public decimal PackagePrice { get; set; }
        public decimal PackageAmount { get; set; }
    }
}