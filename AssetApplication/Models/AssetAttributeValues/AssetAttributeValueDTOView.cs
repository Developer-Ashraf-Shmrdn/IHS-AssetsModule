

namespace AssetApplication
{
    public record AssetAttributeValueDTOView(): AssetAttributeValueDTO
    {
        public Guid AssetAttributeValueID { get; set; }
        public string AttributeValue { get; set; }
        public string AttributeName { get; set; }
        public int DisplayIndex { get; set; }
    }
}
