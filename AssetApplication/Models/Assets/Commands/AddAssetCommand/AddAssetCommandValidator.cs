using AssetDomain;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using SharedApplication;

namespace AssetApplication
{

    public sealed class AddMenuCategoryCommandValidator : AbstractValidator<AddAssetCommand>
    {
        public AddMenuCategoryCommandValidator(HeaderTools headerTools, IConfiguration configuration,
            IAssetRepository<Assets, LanguageDTO> repository,
            IMediator mediator, IHttpContextAccessor httpContextAccessor,RequestTools requestTools)
        {
            var schemaName = headerTools.SchemaName;



            //  Business Validation
            RuleFor(entity => entity.Asset.ProductID)
               .MustAsync(async (ID, _) =>
               {
                   return await requestTools.CheckProductID(ID);
               })
               .WithMessage("Wrong Product.");
            RuleFor(entity => entity.Asset.AssetSerialNumber)
                .MustAsync(async (Value, _) =>
                {
                    return await repository.ExistsAsync(e => e.AssetSerialNumber != Value);
                }).WithMessage("Serial number must be unique");

            
                


        }
    }


}
