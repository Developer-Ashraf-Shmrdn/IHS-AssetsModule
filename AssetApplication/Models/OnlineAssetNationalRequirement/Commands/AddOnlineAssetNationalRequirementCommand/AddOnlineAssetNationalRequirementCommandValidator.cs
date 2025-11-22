using AssetDomain;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using SharedApplication;

namespace AssetApplication
{

    public sealed class AddOnlineAssetNationalRequirementCommandValidator : AbstractValidator<AddOnlineAssetNationalRequirementCommand>
    {
        public AddOnlineAssetNationalRequirementCommandValidator(HeaderTools headerTools, IConfiguration configuration,
            IAssetRepository<OnlineAssetNationalRequirements, LanguageDTO> repository,
            IMediator mediator, IHttpContextAccessor httpContextAccessor,RequestTools requestTools)
        {
            var schemaName = headerTools.SchemaName;



            //  Business Validation
            RuleFor(entity => entity.OnlineAssetNationalRequirement.NationalID)
               .MustAsync(async (ID, _) =>
               {
                   return await requestTools.CheckCountryID(ID);
               })
               .WithMessage("Wrong national.");
            RuleFor(entity => entity.Asset.AssetSerialNumber)
                .MustAsync(async (Value, _) =>
                {
                    return await repository.ExistsAsync(e => e.AssetSerialNumber != Value);
                }).WithMessage("Serial number must be unique");

            
                


        }
    }


}
