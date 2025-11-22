
using AssetDomain;
using SharedApplication;
namespace AssetApplication
{

    public record AddAssetAttributeValueCommand(AssetAttributeValueDTO AssetAttributeValue) : ICommand<AssetAttributeValues>;
}
