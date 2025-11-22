
using AssetDomain;
using MediatR;
using SharedApplication;


namespace AssetApplication
{
    public sealed class CheckAssetAttributeValueIDQueryHandler : IRequestHandler<CheckAssetAttributeValueIDQuery, bool>
    {
        private readonly IAssetRepository<AssetAttributeValues, LanguageDTO> repository;
        public CheckAssetAttributeValueIDQueryHandler(IAssetRepository<AssetAttributeValues, LanguageDTO> repository)
        {
            this.repository = repository;
        }
        public async Task<bool> Handle(CheckAssetAttributeValueIDQuery request, CancellationToken cancellationToken)
        {
            return await repository.ExistsAsync(entity => entity.AssetAttributeValueID == request.AssetAttributeValueID);
        }
    }
}
