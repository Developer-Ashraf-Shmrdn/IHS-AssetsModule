
using AssetApplication;
using AssetDomain;
using SharedApplication;



namespace AssetApplication
{
    public sealed class CheckAssetIDQueryRedirectConnection : AbstractRedirectClientConnectionDirection<CheckAssetIDQuery>
    {

        

        public CheckAssetIDQueryRedirectConnection(
            //IUnitOfWorkForShopDbContext unitOfWork,
            // IShopRepository<MenuCategory,LanguageDTO> repository
            //,
            IGetClientConnectionString clientConnectionString, IAssetRepository<Assets, LanguageDTO> translationRepository
            )
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           //SharedTools.UpdateClientRepositoryDirectionForContext(repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(translationRepository, clientConnectionString.ConnectionString);
        }

        
    }
}
