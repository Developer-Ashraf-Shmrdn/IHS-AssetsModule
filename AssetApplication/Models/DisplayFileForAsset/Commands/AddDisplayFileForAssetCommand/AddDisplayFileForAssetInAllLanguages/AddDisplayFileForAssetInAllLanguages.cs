using  SharedDomain;
using Rebus.Bus;
using Rebus.Handlers;
using Rebus.Sagas;

using SharedApplication;
using AssetDomain;



namespace AssetApplication
{


    public class AddDisplayFileForAssetInLanguageOrchestration : Saga<AddingDisplayFileForAssetRoot>, IAmInitiatedBy<StartAddingDisplayFileForAsset>
        , IHandleMessages<AddingDisplayFileForAsset>
    {
        readonly IBus bus;
        readonly IAssetRepository<DisplayFileForAssetTranslation, LanguageDTO> repositoryBaseAdd;
        private readonly IGetClientConnectionString getClientConnectionString;

        public AddDisplayFileForAssetInLanguageOrchestration(IBus bus
            , IAssetRepository<DisplayFileForAssetTranslation, LanguageDTO> repositoryBaseAdd
            ,IGetClientConnectionString getClientConnectionString
            ) : base()
        {
            this.bus = bus;
            this.repositoryBaseAdd = repositoryBaseAdd;
            this.getClientConnectionString = getClientConnectionString;
        }

        public async Task Handle(AddingDisplayFileForAsset message)
        {
            await _lock.WaitAsync();
            try
            {
                try
                {
                    getClientConnectionString.ClientID = Data.ClientID;
                    repositoryBaseAdd.ConnectionString = await getClientConnectionString.GetConnectionString();
                    //repositoryBaseAdd.con
                    await repositoryBaseAdd.AddWithLanguage(Data.Entity
                 , message.Language);
                    if (!await SendToAddNew())
                        MarkAsComplete();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("message :" + ex.ToString());
                    throw ex;
                }
            }
            finally
            {
                _lock.Release();
            }


        }
        private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);
        public async Task Handle(StartAddingDisplayFileForAsset message)
        {
            if (!IsNew) return;
            Data.AddingID = message.AddingID;
            Data.Languages = message.Languages;
            Data.Entity = message.Entity;
            Data.ClientID = message.ClientID;
            if (!await SendToAddNew())
                MarkAsComplete();

        }
        private async Task<bool> SendToAddNew()
        {
            var language = await Task.FromResult(Data.Languages.FirstOrDefault());
            if (language != null)
               
            {
                await bus.Send(new AddingDisplayFileForAsset() { AddingID = Data.AddingID, Language = language });
                await Task.FromResult(Data.Languages.Remove(language));
                return true;
            }
            return false;
        }
        protected override void CorrelateMessages(ICorrelationConfig<AddingDisplayFileForAssetRoot> config)
        {
            config.Correlate<StartAddingDisplayFileForAsset>(x => x.AddingID, nameof(AddingDisplayFileForAssetRoot.AddingID));
            config.Correlate<AddingDisplayFileForAsset>(x => x.AddingID, nameof(AddingDisplayFileForAssetRoot.AddingID));

        }
    }

}
