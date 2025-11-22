
using AssetDomain;
using Rebus.Sagas;
using SharedApplication;
using SharedDomain.Models;


namespace AssetApplication
{
    public interface ICustomerViewID
    {
        public Guid CustomerID { get; set; }
        public Guid AssetID { get; set; }
    }
    public record NewOnlineShopStage : ISagaData
    {
        public Guid Id { get; set; }


        public Guid ClientID { get; set; }
        //public Guid StoreID { get; set; }
        public int Revision { get; set; }
        public List<Guid> OnlineAssets { get; set; } = new List<Guid>();

    }
    public record UpdateOnlineAssetAttributsInShopStage
    {



        public Guid ClientID { get; set; }
        public Guid AssetID { get; set; }

    }
    public record AddOnlineAssetInShopStage 
    {



        public Guid ClientID { get; set; }
        public Guid AssetID { get; set; }

    }
    public record RemoveOnlineAssetInShopStage
    {



        public Guid ClientID { get; set; }
        public Guid AssetID { get; set; }

    }
    public class StartNewOnlineShopStage
    //<TEntity> 
    // where TEntity : class
    {
        public Guid ClientID { get; set; }

    }
    public class ChekOnlineShopStage
    //<TEntity> 
    // where TEntity : class
    {

        public Guid ClientID { get; set; }

        //public string AddingID { get; set; }
    }

    public class CheckAssetInOnlineShopStage : ICustomerViewID
    //<TEntity> 
    // where TEntity : class
    {

        public Guid AssetID { get; set; }
        public Guid ClientID { get; set; }
        public Guid CustomerID { get; set; }


    }





    public class BookAssetInOnlineShopStage : ICustomerViewID
    //<TEntity> 
    // where TEntity : class
    {

        public Guid ClientID { get; set; }
        public Guid CustomerID { get; set; }
        public Guid AssetID { get; set; };


        public decimal? UsingPoints { get; set; } = 0;
        public decimal? UsingCredit { get; set; } = 0;

    }

    public class RemoveCustomerAssetViewFromOnlineNodeShopStage
    //<TEntity> 
    // where TEntity : class
    {
        public Guid AssetID { get; set; }
        public Guid ClientID { get; set; }
        public Guid CustomerID { get; set; }

    }
















}