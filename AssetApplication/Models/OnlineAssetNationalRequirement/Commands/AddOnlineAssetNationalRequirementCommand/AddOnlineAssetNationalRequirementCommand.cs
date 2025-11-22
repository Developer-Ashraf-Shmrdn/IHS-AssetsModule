

using AssetDomain;
using SharedApplication;
namespace AssetApplication
{

    public record AddOnlineAssetNationalRequirementCommand(OnlineAssetNationalRequirementDTO OnlineAssetNationalRequirement) : ICommand<OnlineAssetNationalRequirements>;
}
