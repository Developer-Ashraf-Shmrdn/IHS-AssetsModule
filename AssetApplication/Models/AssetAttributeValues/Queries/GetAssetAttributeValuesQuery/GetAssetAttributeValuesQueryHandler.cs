
using AssetDomain;
using MediatR;
using SharedApplication;
using SharedDomain;



namespace AssetApplication
{
    public sealed class GetAssetAttributeValuesQueryHandler : IQueryHandler<GetAssetAttributeValuesQuery, PaginationData<AssetAttributeValueDTOView>>
    {
        private readonly IAssetRepository<AssetAttributeValues, LanguageDTO> repository;
        private readonly IMediator mediator;

        public GetAssetAttributeValuesQueryHandler(IAssetRepository<AssetAttributeValues, LanguageDTO> repository,IMediator mediator)
        {
            this.repository = repository;
            this.mediator = mediator;
        }
        public async Task<PaginationData<AssetAttributeValueDTOView>> Handle(GetAssetAttributeValuesQuery request, CancellationToken cancellationToken)
        {
            var listOfentities = new List<AssetAttributeValueDTOView>();
            var entities = await repository.Find( e=>e.AssetID == request.Pagination.AssetID,request.Pagination);
            foreach (var entity in entities.DataSource)
            {
                listOfentities.Add(await mediator.Send(new GetAssetAttributeValueQuery(entity.AssetAttributeValueID)));
            };
            return new PaginationData<AssetAttributeValueDTOView> {DataSource = listOfentities , Count = entities.Count };
        }
    }
}
