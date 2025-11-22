
using AssetDomain;
using MediatR;
using Microsoft.AspNetCore.Http;
using SharedApplication;



namespace AssetApplication
{
    public sealed class GetAssetAttributeValueQueryHandler : IQueryHandler<GetAssetAttributeValueQuery, AssetAttributeValueDTOView>
    {
        private readonly IAssetRepository<AssetAttributeValues, LanguageDTO> repository;
        private readonly IMediator mediator;
        private readonly RequestTools requestTools;

        public GetAssetAttributeValueQueryHandler(RequestTools requestTools, IMediator mediator,
             IAssetRepository<AssetAttributeValues, LanguageDTO> repository)
        {

            this.repository = repository;
            this.mediator = mediator;
            this.requestTools= requestTools;
        }
        public async Task<AssetAttributeValueDTOView> Handle(GetAssetAttributeValueQuery request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetById(request.AssetAttributeValueID);
            var attributeValue = await requestTools.GetAttributeValue(entity.AttributeValueID);
            
            return new AssetAttributeValueDTOView()
            {
              AttributeValueID = entity.AttributeValueID,
              AttributeValue = SharedTools.GetJsonValue(attributeValue?.ToString(), "attributeValue")?.ToString(),
              AssetAttributeValueID = entity.AssetAttributeValueID,
              AssetID = entity.AssetID,
              AttributeName = SharedTools.GetJsonValue(attributeValue?.ToString(), "attributeName")?.ToString(),
              DisplayIndex = entity.DisplayIndex
            };
        }
    }
}
