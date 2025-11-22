
using AssetDomain;
using MediatR;
using Rebus.Bus;
using SharedApplication;


namespace AssetApplication
{
    public sealed class AddAssetCommandHandler : ICommandHandler<AddAssetCommand, Assets>
    {

        private readonly IMediator mediator;
        private readonly IUnitOfWorkAssetForDbContext unitOfWork;
        private readonly IAssetRepository<Assets, LanguageDTO> repository;
        private readonly IBus bus;
        private readonly IGetClientConnectionString clientConnectionString;

        public AddAssetCommandHandler(IGetClientConnectionString clientConnectionString, IMediator mediator, IUnitOfWorkAssetForDbContext unitOfWork
            , IAssetRepository<Assets, LanguageDTO>repository
            , IBus bus)
        {
            this.mediator = mediator;
            this.unitOfWork = unitOfWork;
            this.repository = repository;
            this.bus = bus;
            this.clientConnectionString = clientConnectionString;
        }


        public async Task<Assets> Handle(AddAssetCommand request, CancellationToken cancellationToken)
        {
            var entity = new Assets()
            {
                AssetID = Guid.NewGuid(),
                AccountID = request.Asset.AccountID,
                AssetSerialNumber = request.Asset.AssetSerialNumber,
                IsActive = request.Asset.IsActive,
                ProductID = request.Asset.ProductID
            };
          
            //TransactionMessage transactionMessage = new TransactionMessage()
            //{ TransactionMessageID = Guid.NewGuid(), CollectionName = "Ftr/StoreTransactions", TransactionState = 0 };
            //repository.Message= transactionMessage;
            await repository.Add(entity);
            if (await unitOfWork.Save())
            {
                // 
                //if (request.Asset.IsOnline)
                //{
                //    await bus.Send(new AddOnlineAssetInShopStage()
                //    {
                //        AssetID = entity.AssetID,
                //        ClientID = clientConnectionString.ClientID,
                //    });
                //}
                return entity;
            }

            return null;
        }
    }
}
