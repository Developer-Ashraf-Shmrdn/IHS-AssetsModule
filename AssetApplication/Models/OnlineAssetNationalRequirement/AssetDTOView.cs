

namespace AssetApplication
{
    public record AssetDTOView() : AssetDTO
    {
        public Guid AssetID { get; set; }
    }
    
}
