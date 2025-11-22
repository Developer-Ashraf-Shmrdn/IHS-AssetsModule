
using AssetDomain;
using SharedApplication;



namespace AssetApplication
{
    public sealed class AddDisplayFileForAssetCommandRedirectConnection : AbstractRedirectClientConnectionDirection<AddDisplayFileForAssetCommand>
    {

        

        public AddDisplayFileForAssetCommandRedirectConnection(IGetClientConnectionString clientConnectionString, IUnitOfWorkAssetForDbContext unitOfWork,
             IAssetRepository<DisplayFileForAsset, LanguageDTO> repository
            )
        {

            SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, clientConnectionString.ConnectionString);
          // SharedTools.UpdateClientRepositoryDirectionForContext(translationRepository, clientConnectionString.ConnectionString);
        }

        
    }
}
