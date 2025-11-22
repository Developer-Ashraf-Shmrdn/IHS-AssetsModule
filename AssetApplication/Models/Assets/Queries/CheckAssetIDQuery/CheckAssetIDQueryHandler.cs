
using AssetDomain;
using MediatR;
using SharedApplication;


namespace AssetApplication
{
    public sealed class CheckAssetIDQueryHandler : IRequestHandler<CheckAssetIDQuery, bool>
    {
        private readonly IAssetRepository<Assets, LanguageDTO> repository;
        public CheckAssetIDQueryHandler(IAssetRepository<Assets, LanguageDTO> repository)
        {
            this.repository = repository;
        }
        public async Task<bool> Handle(CheckAssetIDQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetById( request.AssetID) != null;
        }
    }
}
