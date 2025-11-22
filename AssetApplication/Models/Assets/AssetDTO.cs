

namespace AssetApplication
{
    public record AssetDTO()
    {
        public Guid ProductID { get; set; }
        public string AssetSerialNumber { get; set; }
        public Guid AccountID { get; set; }
        public bool IsActive { get; set; }
      
    }
}
