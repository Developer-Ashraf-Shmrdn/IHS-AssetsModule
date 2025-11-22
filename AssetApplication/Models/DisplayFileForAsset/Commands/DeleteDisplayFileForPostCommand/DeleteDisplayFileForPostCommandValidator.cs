using FluentValidation;

using SharedApplication;
using Microsoft.Extensions.Configuration;
using MediatR;
using BrandingMartProjectDomain;

namespace BrandingMartProjectApplication
{

    public sealed class DeleteDisplayFileForPostCommandValidator : AbstractValidator<DeleteDisplayFileForPostCommand>
    {
        public DeleteDisplayFileForPostCommandValidator(IConfiguration configuration,IMediator mediator
            ,IPostRepository<DisplayFileForPost,LanguageDTO> repository)
        {


            //  Input Validation


            //  Business Validation


            
            RuleFor(e => e.DisplayFileForPostID).MustAsync(async (ID, _) =>
            {
                return await repository.ExistsAsync(e=>e.DisplayFileForPostID==ID);
            }).WithMessage("Display file for post id wrong.");
            
           


        }
    }


}
