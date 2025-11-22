
using AssetDomain;
using MediatR;
using SharedApplication;


namespace AssetApplication
{
    public sealed class CheckDisplayFileForAssetIDQueryHandler : IRequestHandler<CheckDisplayFileForAssetIDQuery, bool>
    {
        private readonly IAssetRepository<DisplayFileForAsset, LanguageDTO> repository;
        public CheckDisplayFileForAssetIDQueryHandler(IAssetRepository<DisplayFileForAsset, LanguageDTO> repository)
        {
            this.repository = repository;
        }
        public async Task<bool> Handle(CheckDisplayFileForAssetIDQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetById( request.DisplayFileForAssetID) != null;
        }
    }
}
