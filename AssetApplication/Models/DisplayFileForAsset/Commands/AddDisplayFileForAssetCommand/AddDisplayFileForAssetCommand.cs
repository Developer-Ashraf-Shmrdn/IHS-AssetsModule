
using AssetDomain;
using SharedApplication;
namespace AssetApplication
{

    public record AddDisplayFileForAssetCommand(DisplayFileForAssetDTO DisplayFileForAsset) : ICommand<DisplayFileForAsset>;
}
