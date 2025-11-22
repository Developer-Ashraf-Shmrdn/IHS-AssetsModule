
using AssetDomain;
using SharedApplication;



namespace AssetApplication
{
    public sealed class GetAssetAttributeValueQueryRedirectConnection : AbstractRedirectClientConnectionDirection<GetAssetAttributeValueQuery>
    {

        

        public GetAssetAttributeValueQueryRedirectConnection(IGetClientConnectionString clientConnectionString,
             //IUnitOfWorkForShopDbContext unitOfWork,

             IAssetRepository<AssetAttributeValues, LanguageDTO> repository
            )
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           //SharedTools.UpdateClientRepositoryDirectionForContext(repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(repository, clientConnectionString.ConnectionString);
        }

        
    }
}
