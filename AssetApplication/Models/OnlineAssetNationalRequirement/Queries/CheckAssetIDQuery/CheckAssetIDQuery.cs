using SharedApplication;


namespace AssetApplication
{
    public record CheckAssetIDQuery(Guid AssetID) :IQuery<bool>;
}
