
using SharedApplication;
using SharedDomain;

namespace AssetApplication
{
    public record GetAssetAttributeValuesQuery(AssetAttributeValuesQuery Pagination) :IQuery<PaginationData<AssetAttributeValueDTOView>>;
}
