

using AssetDomain;
using SharedApplication;
namespace AssetApplication
{

    public record AddAssetCommand(AssetDTO Asset) : ICommand<Assets>;
}
