
using SharedApplication;
using SharedDomain;

namespace AssetApplication
{
    public record GetAssetQuery(Guid AssetID) :IQuery<AssetDTOView>;
}
