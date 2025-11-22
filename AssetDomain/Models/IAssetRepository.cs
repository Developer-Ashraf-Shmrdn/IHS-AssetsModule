
using SharedDomain;
namespace AssetDomain
{
    public interface IAssetRepository<TEntity, TLanguage> : IGenericRepository<TEntity>,IRepositoryGetByLanguages<TEntity>
        , IRepositoryAdd<TEntity>, IRepositoryAddWithLanguages<TEntity, TLanguage>, IRepositoryChecking<TEntity>,
        ISendMessages,INodeConnectionString, ICounterRepository<TEntity>
     where TEntity : class
     where TLanguage : class
    {
       
        // public Task ChangeSchemaInContext(string schema);

    }
}
