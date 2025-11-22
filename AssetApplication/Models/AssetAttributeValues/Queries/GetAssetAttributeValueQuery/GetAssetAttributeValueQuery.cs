
using SharedApplication;
using SharedDomain;

namespace AssetApplication
{
    public record GetAssetAttributeValueQuery(Guid AssetAttributeValueID) :IQuery<AssetAttributeValueDTOView>;
}
