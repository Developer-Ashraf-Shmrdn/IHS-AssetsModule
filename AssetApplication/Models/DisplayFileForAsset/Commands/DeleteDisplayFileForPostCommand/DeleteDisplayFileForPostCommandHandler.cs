

using BrandingMartProjectDomain;
using BrandingMartProjectDomain.Constants;
using FtrProjectApplication;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver.Core.Configuration;
using Rebus.Bus;
using SharedApplication;
using SharedDomain;

namespace BrandingMartProjectApplication
{
    public sealed class DeleteDisplayFileForPostCommandHandler : ICommandHandler<DeleteDisplayFileForPostCommand, bool>
    {

        private readonly IMediator mediator;
        private readonly IPostRepository<DisplayFileForPost, LanguageDTO> repository;
        private  Guid clientID;
        private string connectionString;

        public DeleteDisplayFileForPostCommandHandler(HeaderTools headerTools, IMediator mediator,IConfiguration configuration
            , IPostRepository<DisplayFileForPost, LanguageDTO> repository
            , IHttpContextAccessor httpContextAccessor)
        {
            clientID = headerTools.GetClientID(httpContextAccessor,configuration);
            this.mediator = mediator;
            
            this.repository = repository;
        }


        public async Task<bool> Handle(DeleteDisplayFileForPostCommand request, CancellationToken cancellationToken)
        {
            connectionString = await mediator.Send(new GetClientConnectionStringQuery(clientID));
            repository.ConnectionString = connectionString;
            //var fileType = await SharedTools.GetFileType(configuration, request.PostDisplayFile.FileTypeID);


            return await repository.DelDisplayFileForPost(request.DisplayFileForPostID);
        }
    }
}
