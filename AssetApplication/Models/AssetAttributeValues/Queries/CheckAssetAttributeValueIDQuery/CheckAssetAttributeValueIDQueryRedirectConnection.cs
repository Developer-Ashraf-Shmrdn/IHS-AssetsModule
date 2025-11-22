
using AssetDomain;
using SharedApplication;



namespace AssetApplication
{
    public sealed class CheckAssetAttributeValueIDQueryRedirectConnection : AbstractRedirectClientConnectionDirection<CheckAssetAttributeValueIDQuery>
    {

        

        public CheckAssetAttributeValueIDQueryRedirectConnection(
             //IUnitOfWorkForShopDbContext unitOfWork,
             // IShopRepository<MenuCategory,LanguageDTO> repository
             //,ClientConnectionString clientConnectionString,
             IGetClientConnectionString clientConnectionString, IAssetRepository<AssetAttributeValues, LanguageDTO> repository
            )
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           //SharedTools.UpdateClientRepositoryDirectionForContext(repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(repository, clientConnectionString.ConnectionString);
        }

        
    }
}
