
using AssetDomain;
using SharedApplication;



namespace AssetApplication
{
    public sealed class AddAssetAttributeValueCommandRedirectConnection : AbstractRedirectClientConnectionDirection<AddAssetAttributeValueCommand>
    {

        

        public AddAssetAttributeValueCommandRedirectConnection(IGetClientConnectionString clientConnectionString, IUnitOfWorkAssetForDbContext unitOfWork,
             IAssetRepository<AssetAttributeValues, LanguageDTO> repository
            )
        {

            SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, clientConnectionString.ConnectionString);
          // SharedTools.UpdateClientRepositoryDirectionForContext(translationRepository, clientConnectionString.ConnectionString);
        }

        
    }
}
