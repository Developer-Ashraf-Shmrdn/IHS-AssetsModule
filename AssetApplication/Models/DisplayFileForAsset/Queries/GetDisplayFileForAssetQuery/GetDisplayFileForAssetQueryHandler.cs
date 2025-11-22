
using AssetDomain;
using SharedApplication;
using SharedDomain;


namespace AssetApplication
{
    public sealed class GetDisplayFileForAssetQueryHandler : IQueryHandler<GetDisplayFileForAssetQuery, DisplayFileForAssetDTOView>
    {
        private readonly IAssetRepository<DisplayFileForAsset, LanguageDTO> repository;
        private readonly RequestTools requestTools;
        private readonly IAssetRepository<DisplayFileForAssetTranslation, LanguageDTO> translationRepository;
        private readonly HeaderTools headerTools;

        public GetDisplayFileForAssetQueryHandler(IAssetRepository<DisplayFileForAsset, LanguageDTO> repository,
            IAssetRepository<DisplayFileForAssetTranslation, LanguageDTO> translationRepository,
            RequestTools requestTools,HeaderTools headerTools)
        {
            this.repository = repository;
            this. requestTools = requestTools;
            this.translationRepository = translationRepository;
            this.headerTools = headerTools;
        }
        public async Task<DisplayFileForAssetDTOView> Handle(GetDisplayFileForAssetQuery request, CancellationToken cancellationToken)
        {
            var displayFile = await repository.GetById(request.DisplayFileForAssetID);
            var translationDisplayFile = await translationRepository.GetBySchemaName(e=>e.DisplayFileForAssetID== request.DisplayFileForAssetID,
                headerTools.SchemaName);
            return new DisplayFileForAssetDTOView()
            {
                DisplayFileForAssetID = displayFile.DisplayFileForAssetID,
                DisplayFile = translationDisplayFile.DisplayFile,
                FileCodeNumber = await requestTools.GetFileTypeCodeNumberByID(translationDisplayFile.FileTypeID),
                AssetID = displayFile.AssetID,
                DisplayFileTitle = translationDisplayFile.DisplayFileTitle,
                FileTypeID = translationDisplayFile.FileTypeID,
                IndexOfDisplay = displayFile.IndexOfDisplay
            };
        }
    }
}
