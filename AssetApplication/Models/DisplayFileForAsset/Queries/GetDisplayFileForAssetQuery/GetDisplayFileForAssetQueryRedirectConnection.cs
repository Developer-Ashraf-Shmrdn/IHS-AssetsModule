
using AssetDomain;
using SharedApplication;
using SharedDomain;



namespace AssetApplication
{
    public sealed class GetDisplayFileForPostQueryRedirectConnection : AbstractRedirectClientConnectionDirection<GetDisplayFileForAssetQuery>
    {

        

        public GetDisplayFileForPostQueryRedirectConnection(IGetClientConnectionString clientConnectionString,
            IAssetRepository<DisplayFileForAsset, LanguageDTO> repository,
            IAssetRepository<DisplayFileForAssetTranslation, LanguageDTO> translationRepository)
        {

            SharedTools.UpdateClientRepositoryDirectionForContext(repository, clientConnectionString.ConnectionString);
            SharedTools.UpdateClientRepositoryDirectionForContext(translationRepository, clientConnectionString.ConnectionString);
        }

        
    }
}
