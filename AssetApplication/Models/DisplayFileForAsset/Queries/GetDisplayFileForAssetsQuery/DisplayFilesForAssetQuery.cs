using SharedDomain;

namespace AssetApplication
{
    public record DisplayFilesForAssetQuery() : Pagination
    {
        public Guid AssetID { get; set; }
    };
}
