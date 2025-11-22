
using AssetDomain;
using FluentValidation.Validators;
using MediatR;
using Rebus.Bus;
using SharedApplication;



namespace AssetApplication
{
    public sealed class AddAssetAttributeValueCommandHandler : ICommandHandler<AddAssetAttributeValueCommand, AssetAttributeValues>
    {

        private readonly IMediator mediator;
        private readonly IUnitOfWorkAssetForDbContext unitOfWork;
        private readonly IAssetRepository<AssetAttributeValues, LanguageDTO> repository;
        private readonly IBus bus;
        private readonly IGetClientConnectionString clientConnectionString;

        public AddAssetAttributeValueCommandHandler(IGetClientConnectionString clientConnectionString, IMediator mediator, IUnitOfWorkAssetForDbContext unitOfWork
            , IAssetRepository<AssetAttributeValues, LanguageDTO>repository,IBus bus)
        {
            this.mediator = mediator;
            this.unitOfWork = unitOfWork;
            this.repository = repository;
            this.bus=bus;
            this.clientConnectionString = clientConnectionString;
        }


        public async Task<AssetAttributeValues> Handle(AddAssetAttributeValueCommand request, CancellationToken cancellationToken)
        {
            var  entity = new AssetAttributeValues()
            {
                AssetAttributeValueID = Guid.NewGuid(),
                AssetID = request.AssetAttributeValue.AssetID,  
                AttributeValueID= request.AssetAttributeValue.AttributeValueID,
                DisplayIndex = await repository.GetCountByExpression(e=>e.AssetID == request.AssetAttributeValue.AssetID)
            };
            //TransactionMessage transactionMessage = new TransactionMessage()
            //{ TransactionMessageID = Guid.NewGuid(), CollectionName = "Ftr/StoreTransactions", TransactionState = 0 };
            //repository.Message= transactionMessage;
            if (await unitOfWork.Save())
            {
                return entity;
            }
            return null;
        }
    }
}
