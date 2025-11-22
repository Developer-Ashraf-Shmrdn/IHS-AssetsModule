using SharedApplication;


namespace AssetApplication
{
    public record CheckAssetAttributeValueIDQuery(Guid AssetAttributeValueID) :IQuery<bool>;
}
