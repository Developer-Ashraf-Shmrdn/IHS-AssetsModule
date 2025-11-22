
using DefinitionsDomain;
using SharedApplication;



namespace DefinitionsApplication
{
    public sealed class GetAttributeQueryRedirectConnection : AbstractRedirectClientConnectionDirection<GetAttributeQuery>
    {

        

        public GetAttributeQueryRedirectConnection(
             //IUnitOfWorkForShopDbContext unitOfWork,
             // IShopRepository<MenuCategory,LanguageDTO> repository
             //,
             ClientConnectionString clientConnectionString, IDefinitionRepository<AttributeTranslation, LanguageDTO> translationRepository
            )
        {

            //SharedTools.UpdateClientDirectionForContext(unitOfWork, repository, ClientConnectionString.ConnectionString);
           //SharedTools.UpdateClientRepositoryDirectionForContext(repository, ClientConnectionString.ConnectionString);
           SharedTools.UpdateClientRepositoryDirectionForContext(translationRepository, clientConnectionString.ConnectionString);
        }

        
    }
}
