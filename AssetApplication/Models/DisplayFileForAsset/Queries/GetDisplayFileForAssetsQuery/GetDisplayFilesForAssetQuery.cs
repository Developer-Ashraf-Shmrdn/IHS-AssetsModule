
using SharedApplication;
using SharedDomain;

namespace AssetApplication
{
    public record GetDisplayFilesForAssetQuery(DisplayFilesForAssetQuery DisplayFilesForAssetQuery) : IQuery<PaginationData<DisplayFileForAssetDTOView>>;
}
