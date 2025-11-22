
using AssetDomain;
using SharedApplication;



namespace AssetApplication
{
    public sealed class GetAssetAttributeValuesQueryRedirectConnection : AbstractRedirectClientConnectionDirection<GetAssetAttributeValuesQuery>
    {

        

        public GetAssetAttributeValuesQueryRedirectConnection(ClientConnectionString clientConnectionString,
              //IUnitOfWorkForShopDbContext unitOfWork,
              IAssetRepository<AssetAttributeValues, LanguageDTO> repository
             //,
             //IShopRepository<MenuItemTranslation, LanguageDTO> translationRepository
            )
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(repository, clientConnectionString.ConnectionString);
           //SharedTools.UpdateClientRepositoryDirectionForContext(translationRepository, ClientConnectionString.ConnectionString);
        }

        
    }
}
