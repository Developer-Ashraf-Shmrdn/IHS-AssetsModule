using PointOfSaleDomain;
using SharedApplication;
using SharedDomain;

namespace PointOfSaleApplication
{
    public class PointOfSaleWebSocketMessage : NodeWebSocketMessage
    {
        public Guid LanguageID { get; set; }
        public string Content { get; set; }

    }
    
   
    public class PointOfSaleWebSocketCustomerMessage : NodeWebSocketMessage
    {
        public Guid LanguageID { get; set; }
        public string Content { get; set; }
        public Guid CustomerID { get; set; }

    }
    public class LanguagePointOfSaleWebSocketMessage : IMessageType
    {
        public Guid LanguageID { get; set; }
        public string Content { get; set; }
        public Guid ShopNodeID { get; set; }

    }
    public class CustomerCartWebSocketMessage : IMessageType
    {
        public Guid LanguageID { get; set; }
        public string Content { get; set; }
        public Guid CustomerID { get; set; }
        //public IShopNodeRepository<NodeMenuItemsUserInteraction,LanguageDTO> ShopNodeRepository { get; set; }

    }
}
