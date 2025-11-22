
using AssetDomain;
using SharedApplication;



namespace AssetApplication
{
    public sealed class AddAssetCommandRedirectConnection : AbstractRedirectClientConnectionDirection<AddAssetCommand>
    {

        

        public AddAssetCommandRedirectConnection(IGetClientConnectionString clientConnectionString, IUnitOfWorkAssetForDbContext unitOfWork,
             IAssetRepository<Assets, LanguageDTO> repository
            )
        {

            SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, clientConnectionString.ConnectionString);
          // SharedTools.UpdateClientRepositoryDirectionForContext(translationRepository, clientConnectionString.ConnectionString);
        }

        
    }
}
