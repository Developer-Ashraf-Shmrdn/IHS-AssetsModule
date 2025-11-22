
using AssetDomain;
using Azure.Core;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver.Core.Configuration;
using Rebus.Bus;
using SharedApplication;
using SharedDomain;

namespace AssetApplication
{
    public sealed class AddDisplayFileForAssetCommandHandler : ICommandHandler<AddDisplayFileForAssetCommand, DisplayFileForAsset>
    {

        private readonly IMediator mediator;
        private readonly IUnitOfWorkAssetForDbContext unitOfWork;
        private readonly string schemaName;
        private readonly IAssetRepository<DisplayFileForAsset, LanguageDTO> repository;
        private readonly RequestTools requestTools;
        private readonly IBus bus;
        private Guid clientID;
        private readonly IConfiguration configuration;
        private string connectionString;

        public AddDisplayFileForAssetCommandHandler(HeaderTools headerTools, IConfiguration configuration, IMediator mediator,
            IUnitOfWorkAssetForDbContext unitOfWork
            , IAssetRepository<DisplayFileForAsset, LanguageDTO> repository
            , IBus bus, IHttpContextAccessor httpContextAccessor, RequestTools requestTools)
        {
            clientID = headerTools.GetClientID(httpContextAccessor, configuration);
            this.configuration = configuration;
            this.mediator = mediator;
            this.unitOfWork = unitOfWork;
            schemaName = headerTools.SchemaName;
            this.repository = repository;
            this.requestTools = requestTools;
            this.bus = bus;
        }


        public async Task<DisplayFileForAsset> Handle(AddDisplayFileForAssetCommand request, CancellationToken cancellationToken)
        {
           
            var entity = new DisplayFileForAsset()
            {
                DisplayFileForAssetID = Guid.NewGuid(),
                AssetID = request.DisplayFileForAsset.AssetID,
                IndexOfDisplay = await repository.GetCountByExpression(e => e.AssetID == request.DisplayFileForAsset.AssetID)
            };
            await repository.Add(entity);
            if (await unitOfWork.Save())
            {
                var languages = await mediator.Send(new GetLanguagesDTOQuery(new LanguagesQuery()
                { ActiveStatus = 2, PageSize = 1000, PageNumber = 1 }, "Database"
          ));
                await bus.Send(new StartAddingDisplayFileForAsset()
                {
                    Entity = new DisplayFileForAssetTranslation()
                    {
                        FileTypeID = Guid.Parse(SharedTools.GetJsonValue(await requestTools.GetFileTypeByFileExtension(Path.GetExtension(request.DisplayFileForPost.DisplayFile)),
                                        "fileTypeID").ToString()),
                        DisplayFile = request.DisplayFileForAsset.DisplayFile,
                        DisplayFileTitle = request.DisplayFileForAsset.DisplayFileTitle,
                        DisplayFileForAssetID = entity.DisplayFileForAssetID,
                    }
                      ,
                    Languages = new List<LanguageDTO>(languages.DataSource)
                    ,
                    AddingID = Guid.NewGuid(),
                    ClientID = clientID
                });

                return entity;
            }
            return null;
        }
    }
}

