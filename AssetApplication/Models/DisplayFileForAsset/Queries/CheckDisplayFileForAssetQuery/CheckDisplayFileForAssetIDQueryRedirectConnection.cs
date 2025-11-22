
using AssetApplication;
using AssetDomain;
using SharedApplication;



namespace AssetApplication
{
    public sealed class CheckDisplayFileForAssetIDQueryRedirectConnection : AbstractRedirectClientConnectionDirection<CheckDisplayFileForAssetIDQuery>
    {

        

        public CheckDisplayFileForAssetIDQueryRedirectConnection(
            //IUnitOfWorkForShopDbContext unitOfWork,
            // IShopRepository<MenuCategory,LanguageDTO> repository
            //,
            IGetClientConnectionString clientConnectionString, IAssetRepository<DisplayFileForAsset, LanguageDTO> repository
            )
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           //SharedTools.UpdateClientRepositoryDirectionForContext(repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(repository, clientConnectionString.ConnectionString);
        }

        
    }
}
