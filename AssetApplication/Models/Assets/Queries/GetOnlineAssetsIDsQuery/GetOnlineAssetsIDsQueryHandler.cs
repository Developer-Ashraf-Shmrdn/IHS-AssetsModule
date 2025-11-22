
using SharedDomain;
using SharedApplication;
using AssetDomain;




namespace AssetApplication
{
    public sealed class GetOnlineAssetsIDsQueryHandler : IQueryHandler<GetOnlineAssetsIDsQuery, List<Guid>>
    {
        private readonly IAssetRepository<Assets, LanguageDTO> repository;
        public GetOnlineAssetsIDsQueryHandler(IAssetRepository<Assets, LanguageDTO> repository)
        {
            this.repository = repository;
        }
        public async Task<List<Guid>> Handle(GetOnlineAssetsIDsQuery request, CancellationToken cancellationToken)
        {
            //var entities = new List<AttributeDTOView>();
            var entities= await repository.Find(e=>e.IsOnline,new Pagination()
            {
                PageNumber = 1,
                PageSize = int.MaxValue,
            });
            return entities.DataSource
                   .Select(x => x.AssetID)   // <-- put the actual PK field here
                   .ToList();


        }
    }
}
