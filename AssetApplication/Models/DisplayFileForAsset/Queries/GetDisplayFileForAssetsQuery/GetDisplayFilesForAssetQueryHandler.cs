
using AssetDomain;
using MediatR;
using SharedApplication;
using SharedDomain;


namespace AssetApplication
{
    public sealed class GetDisplayFilesForAssetQueryHandler : IQueryHandler<GetDisplayFilesForAssetQuery, PaginationData<DisplayFileForAssetDTOView>>
    {
        private readonly IAssetRepository<DisplayFileForAsset, LanguageDTO> repository;
        private readonly RequestTools requestTools;
        private readonly IMediator mediator;

        public GetDisplayFilesForAssetQueryHandler(IAssetRepository<DisplayFileForAsset, LanguageDTO> repository,RequestTools requestTools,
            IMediator mediator)
        {
            this.repository = repository;
            this. requestTools = requestTools;
            this.mediator = mediator;
        }
        public async Task<PaginationData<DisplayFileForAssetDTOView>> Handle(GetDisplayFilesForAssetQuery request, CancellationToken cancellationToken)
        {
            var displayFilesForAsset = new List<DisplayFileForAssetDTOView>();
            var displayFiles = await repository.Find(e=>e.AssetID ==request.DisplayFilesForAssetQuery.AssetID, 
                new Pagination() 
                {
                    PageNumber=request.DisplayFilesForAssetQuery.PageNumber,
                    PageSize=request.DisplayFilesForAssetQuery.PageSize  
                });
            foreach (var displayFile in displayFiles.DataSource)
            {
                displayFilesForAsset.Add(await mediator.Send(new GetDisplayFileForAssetQuery(displayFile.DisplayFileForAssetID))) ;
            }
            return new PaginationData<DisplayFileForAssetDTOView>() { DataSource = displayFilesForAsset, Count = displayFiles.Count };
        }
    }
}
