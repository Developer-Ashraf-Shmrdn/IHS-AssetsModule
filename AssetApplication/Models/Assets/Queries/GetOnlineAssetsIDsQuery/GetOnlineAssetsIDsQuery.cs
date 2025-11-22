
using SharedApplication;
using SharedDomain;

namespace AssetApplication
{
    public record GetOnlineAssetsIDsQuery() :IQuery<List<Guid>>;
}
