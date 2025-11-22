
using AssetDomain;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using SharedApplication;


namespace AssetApplication
{

    public sealed class AddAssetAttributeValueCommandValidator : AbstractValidator<AddAssetAttributeValueCommand>
    {
        public AddAssetAttributeValueCommandValidator(HeaderTools headerTools, IHttpContextAccessor httpContextAccessor,IMediator mediator,
            IAssetRepository<AssetAttributeValues, LanguageDTO> translationRepository)
        {

          
            

            //  Business Validation


            RuleFor(entity => new { entity.AssetAttributeValue.AssetID , entity.AssetAttributeValue.AttributeValueID})
               .MustAsync(async (Entity, _) =>
               {
                   return !await translationRepository.ExistsAsync (e=>e.AssetID== Entity.AssetID && e.AttributeValueID== Entity.AttributeValueID);
               }).WithName("attributeValueID")
               .WithMessage("Asset must have one attribute value for same attribuit category.");
            


        }
    }


}
