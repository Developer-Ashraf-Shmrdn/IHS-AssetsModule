
using AssetDomain;
using SharedApplication;
using SharedDomain;




namespace AssetApplication
{
    public sealed class GetAttributeQueryHandler : IQueryHandler<GetAssetQuery, AssetDTOView>
    {
        private readonly IAssetRepository<Assets, LanguageDTO> repository;

        public string schemaName { get; set; }

        public GetAssetQueryHandler(HeaderTools headerTools, IAssetRepository<Assets, LanguageDTO> repository)
        {
            this.repository = repository;
            schemaName = headerTools.SchemaName;
        }
        public async Task<AssetDTOView> Handle(GetAssetQuery request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetById(request.AssetID);
            return new AttributeDTOView() { AttributeID = entity .AttributeID, AttributeName = entity .AttributeName } ;
        }
    }
}
