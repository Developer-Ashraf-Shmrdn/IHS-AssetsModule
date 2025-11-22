
using AssetDomain;
using SharedApplication;
using SharedDomain;



namespace AssetApplication
{
    public sealed class GetDisplayFilesForPostQueryRedirectConnection : AbstractRedirectClientConnectionDirection<GetDisplayFilesForAssetQuery>
    {

        

        public GetDisplayFilesForPostQueryRedirectConnection(IGetClientConnectionString clientConnectionString,
            IAssetRepository<DisplayFileForAsset, LanguageDTO> repository)
        {

            SharedTools.UpdateClientRepositoryDirectionForContext(repository, clientConnectionString.ConnectionString);
            //SharedTools.UpdateClientRepositoryDirectionForContext(translationRepository, clientConnectionString.ConnectionString);
        }

        
    }
}
