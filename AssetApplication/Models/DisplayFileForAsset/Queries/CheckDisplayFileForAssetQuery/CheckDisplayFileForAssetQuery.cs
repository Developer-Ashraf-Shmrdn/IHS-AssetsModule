using SharedApplication;


namespace AssetApplication
{
    public record CheckDisplayFileForAssetIDQuery(Guid DisplayFileForAssetID) :IQuery<bool>;
}
