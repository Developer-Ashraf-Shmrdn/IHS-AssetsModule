using FluentValidation;
using Microsoft.Extensions.Configuration;
using MediatR;


namespace AssetApplication
{

    public sealed class AddDisplayFileForAssetCommandValidator : AbstractValidator<AddDisplayFileForAssetCommand>
    {
        public AddDisplayFileForAssetCommandValidator(IConfiguration configuration,IMediator mediator)
        {


            //  Input Validation


            //  Business Validation

            //RuleFor(e => e.DisplayFileForPost.DisplayFile)
            //    .MustAsync(async(PathValue,_)=>
            //    {
            //        var result = !string.IsNullOrEmpty(PathValue) && await SharedTools.CheckFilePath(configuration, PathValue);
            //        return result;
            //    }
            //    )
            //    .WithMessage("Wrong file.");
            
            RuleFor(e => e.DisplayFileForAsset.AssetID).MustAsync(async (ID, _) =>
            {
                return await mediator.Send(new CheckAssetIDQuery(ID));
            }).WithMessage("Asset id is wrong.");
            
            //RuleFor(e => e.DisplayFileForPost.FileTypeID).MustAsync(async (ID, _) =>
            //{
            //    return await SharedTools.CheckFileTypeID(configuration,ID);
            //}).WithMessage("File type id wrong.");


        }
    }


}
