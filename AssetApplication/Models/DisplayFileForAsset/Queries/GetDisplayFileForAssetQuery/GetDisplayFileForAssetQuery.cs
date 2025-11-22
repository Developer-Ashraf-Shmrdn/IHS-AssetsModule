
using SharedApplication;
using SharedDomain;

namespace AssetApplication
{
    public record GetDisplayFileForAssetQuery(Guid DisplayFileForAssetID) : IQuery<DisplayFileForAssetDTOView>;
}
