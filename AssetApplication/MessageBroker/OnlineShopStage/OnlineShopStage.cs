
using Amazon.Runtime.Internal;
using AssetDomain;
using Azure.Core;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver.Linq;
using Newtonsoft.Json;
using Rebus.Bus;
using Rebus.Config;
using Rebus.Handlers;
using Rebus.Messages;
using Rebus.Pipeline;
using Rebus.Sagas;
using SharedApplication;
using SharedDomain;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using static SharedApplication.SharedTools;
using static System.Runtime.InteropServices.JavaScript.JSType;





namespace AssetApplication
{



    public class OnlineShopStage : Saga<NewOnlineShopStage>, IAmInitiatedBy<StartNewOnlineShopStage>
     
       ,IHandleMessages<AddOnlineAssetInShopStage>
       ,IHandleMessages<RemoveOnlineAssetInShopStage>


    {
        private readonly RouteAuthenticationAndAuthorization routeAuthenticationAndAuthorization;
        private readonly RequestTools requestTools;

        //readonly ICRMRepository<VerificationCode> repository;
        private readonly IMediator mediator;
        private readonly IGetClientConnectionString getClientConnectionString;
        private readonly IBus bus;
        private readonly IConfiguration configuration;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly ScheduledDelegateService scheduledDelegateService;
        private readonly ClientConnectionString clientConnectionString;
        private readonly HeaderTools headerTools;
        private readonly ResponseTracker<List<ShopNodeMenuItemDTOView>> shopNodeMenuItemDTOViewResponseTracker;
        private readonly ResponseTracker<BooleanEntity> booleanEntityResponseTracker;
        private readonly ResponseTracker<List<CustomerCartItems>> customerCartItemsResponseTracker;
        private readonly ResponseTracker<CustomerCartInfo> customerCartInfoResponseTracker;

        //private readonly IFilterService<MenuItemDTOView> filterService;

        public OnlineShopStage(RequestTools requestTools, ClientConnectionString clientConnectionString, IMediator mediator, IBus bus
            , IGetClientConnectionString getClientConnectionString, IConfiguration configuration,
       IHttpContextAccessor httpContextAccessor, ScheduledDelegateService scheduledDelegateService
            , HeaderTools headerTools, RouteAuthenticationAndAuthorization routeAuthenticationAndAuthorization,
       ResponseTracker<List<ShopNodeMenuItemDTOView>> shopNodeMenuItemDTOViewResponseTracker,
       ResponseTracker<BooleanEntity> booleanEntityResponseTracker,
       ResponseTracker<List<CustomerCartItems>> customerCartItemsResponseTracker,
       ResponseTracker<CustomerCartInfo> customerCartInfoResponseTracker) : base()
        {
            this.routeAuthenticationAndAuthorization = routeAuthenticationAndAuthorization;
            this.requestTools = requestTools;
            this.mediator = mediator;
            this.getClientConnectionString = getClientConnectionString;
            this.bus = bus;
            this.configuration = configuration;
            this.httpContextAccessor = httpContextAccessor;
            this.scheduledDelegateService = scheduledDelegateService;
            this.clientConnectionString = clientConnectionString;
            this.headerTools = headerTools;
            // this.filterService = filterService;
            this.shopNodeMenuItemDTOViewResponseTracker = shopNodeMenuItemDTOViewResponseTracker;
            this.booleanEntityResponseTracker = booleanEntityResponseTracker;
            this.customerCartItemsResponseTracker = customerCartItemsResponseTracker;
            this.customerCartInfoResponseTracker = customerCartInfoResponseTracker;
        }

        protected override void CorrelateMessages(ICorrelationConfig<NewOnlineShopStage> config)
        {
            config.Correlate<StartNewOnlineShopStage>(x => x.ClientID
            , nameof(NewOnlineShopStage.ClientID));
            config.Correlate<AddOnlineAssetInShopStage>(x => x.ClientID
            , nameof(NewOnlineShopStage.ClientID));
            config.Correlate<RemoveOnlineAssetInShopStage>(x => x.ClientID
            , nameof(NewOnlineShopStage.ClientID));
          

        }
        public async Task Handle(StartNewOnlineShopStage message)
        {
            if (!IsNew) return;
            Data.ClientID = message.ClientID;
           // Data.OnlineAssets = new List<Guid>();

            await SetConnectionProperties();
            Data.OnlineAssets = await mediator.Send(new GetOnlineAssetsIDsQuery());

        }
        public async Task Handle(AddOnlineAssetInShopStage message)
        {
            Data.OnlineAssets.Add(message.AssetID);

        }
        public async Task Handle(RemoveOnlineAssetInShopStage message)
        {
            Data.OnlineAssets.Remove(message.AssetID);

        }
        private async Task SetConnectionProperties()
        {
            try
            {
                getClientConnectionString.ClientID = Data.ClientID;
                clientConnectionString.ConnectionString = await getClientConnectionString.GetConnectionString();
                clientConnectionString.ClientID = Data.ClientID;
                headerTools.NodeID = Data.NodeID;
                headerTools.SchemaName = "ENG_US";
            }
            catch (Exception ex)
            {
                Console.WriteLine("ex:" + ex.Message);
                //throw;
            }

            //NodeConnectionString.NodeID = Data.NodeID;
            //HeaderTools.SchemaName = Data.NodeShopStage.SchemaName;
            //return Task.CompletedTask;
        }
        public async Task Handle(AddNewNodeMenuItemIntoOnlineNodeShopStage message)
        {
            int index = Data.NodeMenuItems.FindIndex(item => item.NodeMenuItemID == message.NodeMenuItemID);
            await SetConnectionProperties();
            if (index == -1)
            {
                var item = await mediator.Send(new GetNodeMenuItemQuery(message.NodeMenuItemID));
                Data.NodeMenuItems.Add(item);

            }

            var languages = await mediator.Send(new GetLanguagesDTOQuery(new LanguagesQuery()
            {
                ActiveStatus = 1,
                PageNumber = 1,
                PageSize = int.MaxValue
            }));
            Console.WriteLine("languages:" + languages);
            foreach (var lang in languages.DataSource)
            {
                headerTools.LanguageID = lang.languageID.ToString();
                headerTools.SchemaName = lang.shortName;
                var item = await mediator.Send(new GetNodeMenuItemQuery(message.NodeMenuItemID));
                Console.WriteLine("item:" + item);
                await Extensions.SocketService.SendMessageAsync("/NodeShope", new LanguagePointOfSaleWebSocketMessage()
                {
                    ShopNodeID = Data.NodeID,
                    LanguageID = lang.languageID,
                    Content = WebSocketMessageHelper.CreateWebSocketMessage("Insert", "nodeMenuItemID", new ShopNodeMenuItemDTOView()
                    {
                        CanReturn = item.CanReturn,
                        Discount = item.Discount,
                        HeightCm = item.HeightCm,
                        IndexOflike = item.IndexOflike,
                        IsActive = item.IsActive,
                        IsAvailable = item.IsAvailable,
                        ItemImage = item.ItemImage,
                        Keywords = item.Keywords,
                        LengthCm = item.LengthCm,
                        MenuCategoryID = item.MenuCategoryID,
                        MenuCategoryName = item.MenuCategoryName,
                        MenuItemDescription = item.MenuItemDescription,
                        MenuItemID = item.MenuItemID,
                        MenuItemName = item.MenuItemName,
                        NodeAddress = item.NodeAddress,
                        NodeID = item.NodeID,
                        NodeMenuItemID = item.NodeID,
                        Node_Name = item.Node_Name,
                        NumberOfDislikes = item.NumberOfDislikes,
                        NumberOfLikes = item.NumberOfLikes,
                        NumberOfOrders = item.NumberOfOrders,
                        NumberOfReviews = item.NumberOfReviews,
                        PackageDegree = item.PackageDegree,
                        PreparingTimeAmountPerMinute = item.PreparingTimeAmountPerMinute,
                        Price = item.Price,
                        Rate = item.Rate,
                        RewardPoints = item.RewardPoints,
                        Size = item.Size,
                        SKU = item.SKU,
                        TaxAmount = item.TaxAmount,
                        TaxTypeID = item.TaxTypeID,
                        WeightKg = item.WeightKg,
                        WidthCm = item.WidthCm
                    }),


                });
            }

            // Data.CartItems.Add(new CartItems() { MenuItemID = item.MenuItemID, NodeMenuItemID = message.NodeMenuItemID });
            //await Extensions.SocketService.SendMessageAsync("/NodeShope", new PointOfSaleWebSocketMessage()
            //{
            //    ShopNodeID = Data.NodeID,
            //   // LanguageID = Data.NodeShopStage.LanguageID,
            //    Content = WebSocketMessageHelper.CreateWebSocketMessage("Insert",
            //    GetRootDataSourceDataSourceName(Extensions.Configuration), item),

            //});
        }
        public async Task Handle(AddOrEditCustomerCartWithItemIntoOnlineNodeShopStage message)
        {



            Console.WriteLine("AddOrEditCustomerCartWithItemIntoOnlineNodeShopStage");

            //var customerCarts = Data.CustomerCartItems.FindAll(e => e.CustomerCartID == message.CustomerCartID);
            //Console.WriteLine("customerCart: " + (customerCarts != null ? customerCarts.ToString() : "null"));
            //await SetConnectionProperties();
            //if (customerCarts != null)
            //{


            //}
            //else
            //{


            //    Data.CustomerCartItems.Add(message.CustomerCartItem);
            //    await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage()
            //    {
            //        CustomerID = message.CustomerCartItem.CustomerID,
            //        Content = WebSocketMessageHelper.CreateWebSocketMessage("Insert", GetCustomerCartDataSourceDataSourceName(), message.CustomerCartItem),

            //    });
            //    //await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage()
            //    //{
            //    //    CustomerID = customerCart.CustomerID,
            //    //    Content = WebSocketMessageHelper.CreateWebSocketMessage("Insert", GetCustomerCartInfoDataSourceDataSourceName(),
            //    //        await mediator.Send(new GetCustomerCartInfoQuery())),

            //    //});
            //}



            try
            {
                if (message.CustomerCartItem.Quantity > 0)
                {
                    var customerCartItem = Data.CustomerCartItems?
                    .FirstOrDefault(e => e.CustomerCartItemID == message.CustomerCartItem.CustomerCartItemID);
                    if (customerCartItem != null)
                    {


                        customerCartItem.Quantity = message.CustomerCartItem.Quantity;
                        await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage()
                        {
                            CustomerID = message.CustomerID,
                            Content = WebSocketMessageHelper.CreateWebSocketMessage("Update", GetCustomerCartDataSourceDataSourceName()
                            , new BaseCustomerCartItems(customerCartItem)),

                        });

                        //await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage()
                        //{
                        //    CustomerID = customerCart.CustomerID,
                        //    Content = WebSocketMessageHelper.CreateWebSocketMessage("Update", GetCustomerCartInfoDataSourceDataSourceName(),
                        //    await mediator.Send(new GetCustomerCartInfoQuery())),

                        //});
                    }
                    else
                    {



                        await SetConnectionProperties();
                        headerTools.SchemaName = message.CustomerRequestLanguageName;
                        var item = await mediator.Send(new GetNodeMenuItemQuery(message.CustomerCartItem.NodeMenuItemID));
                        Data.CustomerCartItems.Add(message.CustomerCartItem);
                        await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage()
                        {
                            CustomerID = message.CustomerID,
                            Content = WebSocketMessageHelper.CreateWebSocketMessage("Insert", GetCustomerCartDataSourceDataSourceName(),
                           new CartItemsDTOView(message.CustomerCartItem, item.MenuItemName, item.MenuItemDescription, item.ItemImage, item.IsAvailable)),


                        });
                        //await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage()
                        //{
                        //    CustomerID = customerCart.CustomerID,
                        //    Content = WebSocketMessageHelper.CreateWebSocketMessage("Insert", GetCustomerCartInfoDataSourceDataSourceName(),
                        //    await mediator.Send(new GetCustomerCartInfoQuery())),

                        //});
                    }
                    // var otherPayments = Data.OtherPaymentsDTOView.FirstOrDefault(e => e.Key == message.CustomerCartID).Value;
                    await bus.Send(new UpdateCustomerCartInfoIntoOnlineNodeShopStage()
                    {
                        ClientID = message.ClientID,
                        CustomerID = message.CustomerID,
                        NodeID = message.NodeID,
                        CustomerAddressLocationID = message.CustomerAddressLocationID,
                        NodeMaxDistanceID = message.NodeMaxDistanceID,
                        IsFastWay = message.IsFastWay,
                        UsingPoints = message?.UsingPoints,
                        UsingCredit = message?.UsingCredit,
                    });
                }
                else
                {
                    await SetConnectionProperties();
                    await mediator.Send(new DeleteCustomerCartItemCommand(message.CustomerCartItem.CustomerCartItemID, message.IsFastWay));
                }
            }
            catch (Exception)
            {

                throw;
            }
            //Guid id = message.CartItem.CartItemID;
            //DateTime scheduledTime = DateTime.UtcNow.AddMinutes(1);


            //scheduledDelegateService.Add(id, scheduledTime, async () =>
            //{
            //    await bus.Send(new ReUpdateCustomerCartOnOnlineNodeShopStage()
            //    {
            //        ClientID = message.ClientID,
            //        CustomerID = message.CustomerID,
            //        NodeID = message.NodeID,
            //    });
            //});



        }
        public async Task<CustomerCartInfo> CalculateCustomerCartInfo(string customerCartID, bool isFastWay = false,
            decimal? usingPoints = 0,
          decimal? usingCredit = 0)
        {
            try
            {

                var customerCarts = Data.CustomerCartItems.FindAll(e => e.CustomerCartID == customerCartID
                && (DateTime.UtcNow - e.AddedTime).TotalMinutes < 10);

                if (customerCarts.Count == 0)
                    return new CustomerCartInfo(null);
                var cart = customerCarts.FirstOrDefault();

                if (customerCarts == null)
                    return new CustomerCartInfo(null);
                var customerCartOtherFees = Data.CustomerCartOtherFees.FirstOrDefault(e => e.Key == customerCartID).Value;
                //var otherPayments = Data.OtherPaymentsDTOView.FirstOrDefault(e => e.Key == customerCartID).Value;
                //if (otherPayments == null)
                //    Data.OtherPaymentsDTOView.Add(customerCartID, new OtherPaymentsDTOView(usingPoints, usingCredit));
                //else
                //    otherPayments = new OtherPaymentsDTOView(usingPoints, usingCredit);
                var recentItems = customerCarts
                    //.Where(e => (DateTime.UtcNow - e.AddedTime).TotalMinutes < 10)
                    .ToList();
                Console.WriteLine("before itemDetails");
                var itemDetails = await Task.WhenAll(recentItems.Select(async cartItem =>
                {
                    var menuItem = Data.NodeMenuItems.FirstOrDefault(n => n.NodeMenuItemID == cartItem.NodeMenuItemID);
                    return menuItem != null ? new { MenuItem = menuItem, Quantity = cartItem.Quantity } : null;
                }));

                var validItems = itemDetails.Where(i => i != null).ToList();

                decimal totalAmount = validItems.Sum(i => i.MenuItem.Price * i.Quantity);
                decimal discountAmount = validItems.Sum(i =>
                      ((i.MenuItem.Discount * i.MenuItem.Price) / 100m) * i.Quantity);


                decimal feesAmount = 0;
                int totalShipments = 0;
                Console.WriteLine("after itemDetails");
                if (customerCarts[0].CustomerAddressLocationID != null)
                {
                    Console.WriteLine("before ShipmentPacker");
                    var packer = new ShipmentPacker(
                        maxWeight: Data.StandardVehicleDimensions.MaxWeightKg,
                        maxLength: Data.StandardVehicleDimensions.MaxLengthCm,
                        maxWidth: Data.StandardVehicleDimensions.MaxWidthCm,
                        maxHeight: Data.StandardVehicleDimensions.MaxHeightCm
                    );

                    var itemsGroupedByDegree = validItems
                        .GroupBy(i => i.MenuItem.PackageDegree)
                        .Select(g => new
                        {
                            PackageDegree = g.Key,
                            ShipmentItems = g.SelectMany(item =>
                                Enumerable.Repeat(new ShipmentItem(
                                    WeightKg: item.MenuItem.WeightKg,
                                    LengthCm: item.MenuItem.LengthCm,
                                    WidthCm: item.MenuItem.WidthCm,
                                    HeightCm: item.MenuItem.HeightCm
                                ), (int)Math.Ceiling(item.Quantity))
                            ).ToList()
                        }).ToList();

                    var lockObject = new object();
                    Parallel.ForEach(itemsGroupedByDegree, group =>
                    {
                        int groupShipments = packer.PackItemsIntoShipments(group.ShipmentItems);
                        Interlocked.Add(ref totalShipments, groupShipments);
                    });
                    var shipmentTasks = itemsGroupedByDegree.Select(async group =>
                    {
                        var groupShipments = packer.PackItemsIntoShipments(group.ShipmentItems);
                        return groupShipments;
                    });

                    var shipmentsResult = await Task.WhenAll(shipmentTasks);
                    totalShipments = shipmentsResult.Sum();

                    // Retrieve delivery fees
                    headerTools.ClientID = Data.ClientID;
                    var nodeFees = await requestTools.GetNodeDeliveryDistanceFees(
                        customerCarts.FirstOrDefault().NodeMaxDistanceID,
                        customerCarts.FirstOrDefault().CustomerAddressLocationID
                    );
                    Console.WriteLine("after GetNodeDeliveryDistanceFees");
                    feesAmount = isFastWay ?
                        decimal.Parse(GetJsonValue(nodeFees.ToString(), "specialFees")?.ToString() ?? "0") : decimal.Parse(GetJsonValue(nodeFees.ToString(), "fees")?.ToString() ?? "0");
                }
                Console.WriteLine($"customerCarts:{JsonConvert.SerializeObject(customerCarts)}");
                var result = new CustomerCartInfo(customerCartOtherFees)
                {
                    CartID = customerCarts.LastOrDefault().CartID,
                    PersonID = customerCarts.FirstOrDefault().CustomerID,
                    TotalAmount = totalAmount,
                    // Placeholder for tax calculation
                    FeesAmount = feesAmount,
                    InvoiceItemsDiscountAmount = discountAmount, // Placeholder for discount calculation
                    TotalShipmentsNeeded = totalShipments,
                    UsingPoints = usingPoints,
                    UsingCredit = usingCredit,
                    TotalItemsCount = customerCarts.Count(),
                    TotalItemsRewardPoints = customerCarts.Sum(e => e.RewardPoints),


                };


                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine("CustomerCartInfo ex:" + ex.ToString());
                throw;
            }
        }


        public async Task Handle(UpdateCustomerCartInfoIntoOnlineNodeShopStage message)
        {
            try
            {
                Console.WriteLine("before info:");
                var customerCartInfo = await CalculateCustomerCartInfo(message.CustomerCartID, message.IsFastWay, message.UsingPoints, message.UsingCredit);
                Console.WriteLine("customerCartInfo:", JsonConvert.SerializeObject(customerCartInfo));
                //var customerCartInfo =  new CustomerCartInfo
                //{
                //    PersonID = message.CustomerID,
                //    TotalAmount = 0,
                //    // Placeholder for tax calculation
                //    FeesAmount = 0,
                //    SpecialFeesAmount = 0,
                //    InvoiceItemsDiscountAmount = 0, // Placeholder for discount calculation
                //    TotalShipmentsNeeded = 0
                //};
                await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage()
                {
                    CustomerID = message.CustomerID,
                    Content = WebSocketMessageHelper.CreateWebSocketMessage("Fill", GetCustomerCartInfoDataSourceDataSourceName(),
                         customerCartInfo)

                });


            }
            catch (Exception ex)
            {

                Console.WriteLine("Exception:" + ex.ToString());
            }


        }
        public async Task Handle(ReUpdateCustomerCartOnOnlineNodeShopStage message)
        {
            Console.WriteLine("fired");
            await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage()
            {
                CustomerID = message.CustomerID,
                Content = WebSocketMessageHelper.CreateWebSocketMessage("ReUpdate", GetCustomerCartDataSourceDataSourceName(),
                         true)

            });
            await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage()
            {
                CustomerID = message.CustomerID,
                Content = WebSocketMessageHelper.CreateWebSocketMessage("ReUpdate", GetCustomerCartInfoDataSourceDataSourceName(),
                         true)

            });


        }
        //public async Task Handle(ReUpdateCustomerCartOnOnlineNodeShopStage message)
        //{
        //    await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage()
        //    {
        //        CustomerID = message.CustomerID,
        //        Content = WebSocketMessageHelper.CreateWebSocketMessage("ReUpdate", GetCustomerCartDataSourceDataSourceName(),
        //                 true)

        //    });
        //    await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage()
        //    {
        //        CustomerID = message.CustomerID,
        //        Content = WebSocketMessageHelper.CreateWebSocketMessage("ReUpdate", GetCustomerCartInfoDataSourceDataSourceName(),
        //                 true)

        //    });


        //}
        public string GetCustomerCartDataSourceDataSourceName()
        {
            return "CustomerCart";
        }
        public string GetCustomerOrderDataSourceDataSourceName()
        {
            return "CustomerOrder";
        }
        public string GetCustomerCartInfoDataSourceDataSourceName()
        {
            return "CustomerCartInfo";
        }
        public async Task Handle(SetCustomerCartItemNoteIntoOnlineNodeShopStage message)
        {

            var customerCartItem = Data.CustomerCartItems.Find(e => e.CustomerCartItemID == message.CartItemNote.CustomerCartItemID);
            if (customerCartItem != null)
            {
                customerCartItem.Note = message.CartItemNote.Note;
                await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage()
                {
                    CustomerID = message.CustomerID,
                    Content = WebSocketMessageHelper.CreateWebSocketMessage("Update", GetCustomerCartDataSourceDataSourceName()
                    , new BaseCustomerCartItems(customerCartItem)),

                });
            }


        }
        public async Task Handle(SetCustomerCartPaymentMedthodFeesIntoOnlineNodeShopStage message)
        {
            // Update all items with the same CustomerCartID to include the address
            var customerCartItems = Data.CustomerCartItems
                .Where(e => e.CustomerCartID == message.CustomerCartID)
                .ToList();

            foreach (var item in customerCartItems)
            {
                item.CustomerAddressLocationID = message.CustomerAddressLocationID;
            }

            // Also update the specific cart reference (if needed)
            var customerCart = customerCartItems.FirstOrDefault();
            if (customerCart != null)
                customerCart.CustomerAddressLocationID = message.CustomerAddressLocationID;

            // Handle the fees
            if (Data.CustomerCartOtherFees.ContainsKey(message.CustomerCartID))
            {
                Data.CustomerCartOtherFees[message.CustomerCartID] = message.Fees;
            }
            else
            {
                Data.CustomerCartOtherFees.Add(message.CustomerCartID, message.Fees);
            }

            // Recalculate totals and other info
            var customerCartInfo = await CalculateCustomerCartInfo(
                message.CustomerCartID,
                message.IsFastWay ?? false,
                message.UsingPoints,
                message.UsingCredit
            );

            Console.WriteLine("customerCartInfo: " + JsonConvert.SerializeObject(customerCartInfo));

            // Send updated data to connected clients
            await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage()
            {
                CustomerID = message.CustomerID,
                Content = WebSocketMessageHelper.CreateWebSocketMessage(
                    "Update",
                    GetCustomerCartInfoDataSourceDataSourceName(),
                    customerCartInfo
                )
            });
        }



        public async Task Handle(RemoveCustomerCartItemFromOnlineNodeShopStage message)
        {
            var customerCart = Data.CustomerCartItems.FirstOrDefault(e => e.CustomerCartItemID == message.CustomerCartItemID);

            if (customerCart == null)
            {
                Console.WriteLine($"[WARN] Cart item not found for CustomerCartItemID: {message.CustomerCartItemID}");
                return;
            }

            //var nowUtc = DateTime.UtcNow;
            //var timeSinceAdded = nowUtc - customerCart.AddedTime;
            //var remainingTime = TimeSpan.FromMinutes(10) - timeSinceAdded;



            // Optional: Enable this block if you reintroduce deferring
            /*
            if (remainingTime > TimeSpan.Zero)
            {
                Console.WriteLine($"[INFO] Deferring removal for {remainingTime.TotalSeconds:F2} seconds.");
                await bus.Defer(remainingTime, new RemoveCustomerCartItemFromOnlineNodeShopStage()
                {
                    ClientID = message.ClientID,
                    CustomerCartItemID = message.CustomerCartItemID,
                    CustomerID = message.CustomerID,
                    NodeID = message.NodeID
                });
                return;
            }
            */

            //var customerCartID = customerCart.CustomerCartID;
            //var removedCount = Data.CustomerCartItems.RemoveAll(e => e.CustomerCartItemID == message.CustomerCartItemID);

            Console.WriteLine($"RemovedCount");

            await SetConnectionProperties();
            await mediator.Send(new DeleteCustomerCartItemCommand(message.CustomerCartItemID));
            Console.WriteLine("---------------------------------------------------------");
        }

        public async Task Handle(CleanLaterCartsInOnlineNodeShopStage message)
        {
            Data.CustomerCartItems.RemoveAll(e => (DateTime.Now - e.CartOpenTime).TotalMinutes >= 10);
        }
        private async Task SendSaleItemToPreparing(ShopSaleInvoiceItemDTOView item)
        {
            var stage = new StartNewOrderItemStage
            {
                ClientID = Data.ClientID,
                OrderItemID = item.SaleInvoiceItemID,
                ItemQuantity = item.Quantity,
                PreparingTimeAmountPerMinute = item.PreparingTimeAmountPerMinute
            };

            // Send to your bus (MediatR, Rebus, MassTransit, etc.)
            await bus.Send(stage); // Replace `bus.Send` with your actual bus interface
        }
        public async Task Handle(AddSaleInvoiceItemMessage message)
        {

            // 1️⃣ Get the first item from the list

            Console.WriteLine("========================================AddSaleInvoiceItemMessage===================================");
            Console.WriteLine("========================================AddSaleInvoiceItemMessage===================================");
            await SetConnectionProperties();
            Console.WriteLine("========================================AddSaleInvoiceItemMessage===================================");

            var item = message.SaleInvoiceItems.FirstOrDefault();
            Console.WriteLine($"========================================{JsonConvert.SerializeObject(item)}===================================");
            if (item == null)
            {
                Console.WriteLine("⚠️ No more items to process.");
                return;
            }

            if (message.IsFirst)
            {
                MainSaleTypeSaleInvoice saleInvoiceType =
               message.SaleInvoice.OrderTypeIndex == 0
                  ? new PickupSaleInvoice
                  {
                      SaleInvoiceID = message.SaleInvoiceID,
                      PickupDatetime = DateTime.UtcNow,
                      FeesAmount = 0,
                  }
                  : new DeliverySaleInvoice
                  {
                      CustomerAddressLocationID = message.CustomerAddressLocationID,
                      FeesAmount = message.CustomerCartInfo.FeesAmount,
                      TotalShipmentsNeeded = message.CustomerCartInfo.TotalShipmentsNeeded,
                      SaleInvoiceID = message.SaleInvoiceID,
                  };
                // 2️⃣ Create a new invoice with the first item
                var invoice = await mediator.Send(new AddSaleInvoiceCommand(new BeginSaleInvoiceWithItemDTO(
                     message.SaleInvoice,
                     saleInvoiceType,
                     new CartSaleInvoiceItemDTO()
                     {
                         SaleInvoiceID = message.SaleInvoiceID,
                         Price = item.Price,
                         Discount = item.Discount,
                         NodeMenuItemID = item.NodeMenuItemID,
                         Note = item.Note,
                         Cost = item.Cost,
                         PreparingTimeAmountPerMinute = 1,
                         Quantity = item.Quantity
                     }),
                     message.IsFastWay,
                     message.CustomerCartInfo));

                message.SaleInvoiceID = invoice.SaleInvoice.SaleInvoiceID;
                var saleInvoiceWithItems = new SaleInvoiceWithItems()
                {
                    SaleInvoice = invoice.SaleInvoice,
                    SaleTypeSaleInvoice = saleInvoiceType


                };
                saleInvoiceWithItems.SaleInvoiceItems.Add(invoice.SaleInvoiceItem);
                Data.SaleInvoices.Add(saleInvoiceWithItems);
                Console.WriteLine($"✅ Created invoice with ID: {invoice.SaleInvoice.SaleInvoiceID}");
            }
            else
            {
                // 3️⃣ Add subsequent items
                var saleInvoiceItem=await mediator.Send(new AddSaleInvoiceItemCommand(new CartSaleInvoiceItemDTO()
                {
                    SaleInvoiceID = message.SaleInvoiceID,
                    Price = item.Price,
                    Discount = item.Discount,
                    NodeMenuItemID = item.NodeMenuItemID,
                    Note = item.Note,
                    Cost = item.Cost,
                    PreparingTimeAmountPerMinute = 1,
                    Quantity = item.Quantity,
                }));
                Data.SaleInvoices.FirstOrDefault(e=>e.SaleInvoice.SaleInvoiceID == message.SaleInvoiceID).
                    SaleInvoiceItems.Add(saleInvoiceItem);
                Console.WriteLine($"🧾 Added item {item.NodeMenuItemID} to invoice {message.SaleInvoiceID}");
            }
            var saleInvoice = message.SaleInvoice;
            var orderTypeIndex = saleInvoice.OrderTypeIndex;
            // 4️⃣ Remove the processed item
            message.SaleInvoiceItems.Remove(item);

            // 5️⃣ If there are still more items, send a new message for the next one
            if (message.SaleInvoiceItems.Count > 0)
            {
                var nextMessage = new AddSaleInvoiceItemMessage
                {
                    SaleInvoiceID = message.SaleInvoiceID,
                    SaleInvoiceItems = message.SaleInvoiceItems,
                    SaleInvoice = message.SaleInvoice,
                    IsFirst = false, // mark subsequent ones correctly
                    IsFastWay = message.IsFastWay,
                    CustomerCartInfo = message.CustomerCartInfo,
                    ClientID = message.ClientID,
                    NodeID = message.NodeID,
                    IsDone = message.IsDone,
                    ReceivedAccountID = message.ReceivedAccountID,
                    RefTransactionID = message.RefTransactionID,
                    SaleInvoicePaymentID = message.SaleInvoicePaymentID,
                    CustomerAddressLocationID = message.CustomerAddressLocationID,
                };

                await bus.Send(nextMessage);
            }
            else
            {
                
                await Extensions.SocketService.SendMessageAsync("/ClientNodeShope", new ClientNodeWebSocketMessage()
                {
                    ShopNodeID = headerTools.NodeID,
                    LanguageID = Guid.Parse(headerTools.LanguageID),
                    ClientID = headerTools.ClientID,
                    Content = WebSocketMessageHelper.CreateWebSocketMessage("Insert", "saleInvoice", saleInvoice),



                });
                await bus.Send(new DoneAnotherSaleInvoicePayments()
                {
                    SaleInvoicePaymentID = message.SaleInvoicePaymentID ?? Guid.NewGuid(),
                    ReceivedAccountID = Data.NodeID,
                    CustomerID = saleInvoice.CustomerID,
                });
                if ((message.IsDone.HasValue && message.IsDone.Value && message.SaleInvoicePaymentID.HasValue) || message.CustomerCartInfo.NetPayAmount == 0)
                    await bus.Send(new DonePayment()
                    {
                        IsDone = true,
                        SaleInvoicePaymentID = message.SaleInvoicePaymentID ?? Guid.NewGuid(),
                        ReceivedAccountID = message.ReceivedAccountID,
                        RefTransactionID = message.RefTransactionID,
                        CustomerID = saleInvoice.CustomerID,
                    });
                //await bus.Send(new NewCustomerRequest()
                //{
                //    ClientID = Data.ClientID,
                //    CustomerContactID = saleInvoiceWithItemsDTO.SaleInvoice.CustomerContactID,
                //    ContactCodeNumber = 0,
                //    RegistrationID = saleInvoiceID,
                //    RequestMessage = "Branding Mart E-Shop CRM request for new order.",
                //    ServiceName = "SaleInvoice"

                //});
                //header language to arabic
                Console.WriteLine("SaleInvoiceTemp");
                await bus.Send(new SaleInvoiceTemp()
                {
                    ClientID = Data.ClientID,
                    SaleInvoiceID = message.SaleInvoiceID,
                    NodeID = Data.NodeID,
                    OrderType = orderTypeIndex
                });

                Console.WriteLine("✅ All sale invoice items processed successfully.");
            }

        }

        async Task<bool> AddSaleInvoiceItems(SaleInvoiceWithItemsDTO saleInvoiceWithItemsDTO,
            Guid saleInvoiceID, bool isFastWay, CustomerCartInfo? customerCartInfo, Guid receivedAccountID, Guid? saleInvoicePaymentID = null
            , Guid? refTransactionID = null, bool? isDone = false)
        {
            if (customerCartInfo == null)
                customerCartInfo = new CustomerCartInfo(null);
            SaleInvoiceWithItems saleInvoiceWithItems = new SaleInvoiceWithItems();
            saleInvoiceWithItems.SaleTypeSaleInvoice = saleInvoiceWithItemsDTO.SaleTypeSaleInvoice;
            var insertInvoice = true;

            //var nextMessage = new AddSaleInvoiceItemMessage
            //{
            //    SaleInvoiceID = saleInvoiceID,
            //    SaleInvoiceWithItemsDTO = saleInvoiceWithItemsDTO,
            //    IsFirst = false, // mark subsequent ones correctly
            //    IsFastWay = isFastWay,
            //    CustomerCartInfo = customerCartInfo,
            //    ClientID = Data.ClientID,
            //    NodeID = Data.NodeID,
            //    IsDone = isDone,
            //    ReceivedAccountID = receivedAccountID,
            //    RefTransactionID = refTransactionID,
            //    SaleInvoicePaymentID = saleInvoicePaymentID,
            //};

            //await bus.Send(nextMessage);
            return true;
        }
        public async Task PreparingInvoiceItemProducts(Guid menuItemID)
        {
            var tasks = Data.MenuItemContents
                .Where(e => e.MenuItemID == menuItemID)
                .GroupBy(e => e.ProductID) // avoid conflict per product
                .Select(group => Task.Run(() =>
                {
                    foreach (var MenuItemContent in group)
                    {
                        var allocations = AllocateProductByExpiry(MenuItemContent.ProductID, MenuItemContent.ProductQuantity, Data.StoreProduct);

                        foreach (var alloc in allocations)
                        {
                            Console.WriteLine($"Take {alloc.QuantityTaken} from Partition {alloc.StorePartitionID}, Expiring: {alloc.ExpiredDate}");

                            UpdateStoreQuantity(MenuItemContent.ProductID, alloc.StorePartitionID, alloc.ExpiredDate, -1 * alloc.QuantityTaken);
                        }
                    }
                }));

            // This will wait until ALL tasks are done
            await Task.WhenAll(tasks);

            Console.WriteLine("✅ All product allocations are done.");
        }

        async Task PrepareSaleInvoiceItems(ICollection<ShopSaleInvoiceItemDTOView> saleInvoiceWithItems)
        {
            var tasks = saleInvoiceWithItems.Select(item => SendSaleItemToPreparing(item));
            await Task.WhenAll(tasks);
        }
        public async Task Handle(AddSaleInvoiceWithItemsFromCartIntoOnlineNodeShopStage message)
        {
            var saleInvoiceWithItemsFromCart = Data.CustomerCartItems.FindAll(e => e.CartID == message.CartID);
            if (saleInvoiceWithItemsFromCart.Any())
            {
                //var saleInvoiceWithItemsFromCartInfo = await CalculateCustomerCartInfo(saleInvoiceWithItemsFromCart.FirstOrDefault().CustomerCartID);
                var saleInvoiceWithItems = new SaleInvoiceWithItemsDTO(
                    message.SaleInvoice,
                    message.SaleInvoice.OrderTypeIndex == 0
                        ? new PickupSaleInvoice()
                        {
                            SaleInvoiceID = message.CartID,
                            PickupDatetime = DateTime.UtcNow,
                            FeesAmount = 0,
                        }
                        : new DeliverySaleInvoice
                        {
                            CustomerAddressLocationID = message.CustomerAddressLocationID ?? Guid.Empty,
                            FeesAmount = message.CustomerCartInfo.FeesAmount,
                            TotalShipmentsNeeded = message.CustomerCartInfo.TotalShipmentsNeeded,
                            SaleInvoiceID = message.CartID,

                        },
                    saleInvoiceWithItemsFromCart);
                Data.CustomerCartItems.RemoveAll(e => e.CartID == message.CartID);
                Console.WriteLine(GetCustomerCartInfoDataSourceDataSourceName());
                await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage()
                {
                    CustomerID = message.CustomerID,
                    Content = WebSocketMessageHelper.CreateWebSocketMessage("Clear", GetCustomerCartInfoDataSourceDataSourceName(),
                     new { cartID = message.CartID })

                });
                Console.WriteLine(GetCustomerCartDataSourceDataSourceName());
                await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage()
                {
                    CustomerID = message.CustomerID,
                    Content = WebSocketMessageHelper.CreateWebSocketMessage("Clear", GetCustomerCartDataSourceDataSourceName(),
                     new { })

                });

                //await AddSaleInvoiceItems(saleInvoiceWithItems, message.CartID, message.IsFastWay, message.CustomerCartInfo,
                //     message.ReceivedAccountID, message.SaleInvoicePaymentID, message.RefTransactionID, message.IsPaid);

                var nextMessage = new AddSaleInvoiceItemMessage
                {
                    SaleInvoiceID = message.CartID,
                    SaleInvoice = saleInvoiceWithItems.SaleInvoice,
                    SaleInvoiceItems = saleInvoiceWithItems.SaleInvoiceItems,
                    IsFirst = true, // mark subsequent ones correctly
                    IsFastWay = message.IsFastWay,
                    CustomerCartInfo = message.CustomerCartInfo,
                    ClientID = message.ClientID,
                    NodeID = message.NodeID,
                    IsDone = message.IsPaid,
                    ReceivedAccountID = message.ReceivedAccountID,
                    RefTransactionID = message.RefTransactionID,
                    SaleInvoicePaymentID = message.SaleInvoicePaymentID,
                    CustomerAddressLocationID = message.CustomerAddressLocationID ?? Guid.NewGuid(),
                };

                Console.WriteLine($"AddSaleInvoiceItems:{JsonConvert.SerializeObject(nextMessage)}");
                await bus.Send(nextMessage);
            }
            //MessageContext.Current.Headers.TryGetValue("CorrelationId", out var correlationId) ;

            //ResponseTracker<List<ShopNodeMenuItemDTOView>>.TryGet(correlationId, out var tcs);

            //var customerId = message.CustomerID;
            //var saleInvoiceWithItemsFromCart = Data.CustomerCartItems.FindAll(e => e.CartID == message.CartID);

            //if (saleInvoiceWithItemsFromCart.Any())
            //{
            //    Console.WriteLine($"No cart found for CustomerID: {customerId}");
            //    tcs.SetResult(new List<ShopNodeMenuItemDTOView>()); // Still complete the task
            //}
            //else
            //{
            //    var saleInvoiceWithItems = new SaleInvoiceWithItemsDTO(
            //            message.SaleInvoice,
            //            message.SaleInvoice.OrderTypeIndex == 0?
            //            new PickupSaleInvoice()
            //                   : new DeliverySaleInvoice
            //                   {
            //                       CustomerAddressLocationID = message.CustomerAddressLocationID ?? Guid.Empty
            //                   },
            //            saleInvoiceWithItemsFromCart);


            //    Data.CustomerCartItems.RemoveAll(item =>
            //    saleInvoiceWithItemsFromCart.Any(toRemove => toRemove.CustomerCartItemID == item.CustomerCartItemID));


            //    await AddSaleInvoiceItems(saleInvoiceWithItems, message.CartID);

            //    tcs.SetResult(Data.NodeMenuItems);
            //}
        }
        public async Task Handle(DelaySaleInvoiceWithItemsFromCartIntoOnlineNodeShopStage message)
        {
            if (Data.CartPaymentAttempt.Contains(message.CartID))
                return;
            Data.CartPaymentAttempt.Add(message.CartID);
            // Find all cart items matching the CartID
            var cartItems = Data.CustomerCartItems.FindAll(e => e.CartID == message.CartID);

            if (cartItems.Any())
            {
                // Create single reference time for consistent delay
                var newTime = message.NewCartItemsAddedTime.AddMinutes(-5);

                // Update all matching items
                foreach (var item in cartItems)
                {
                    // Only update if the new time is actually later than current time
                    if (item.AddedTime < newTime)
                    {
                        item.AddedTime = newTime;

                        // Consider adding logging for audit trail
                        // logger.LogInformation($"Delayed cart item {item.CustomerCartItemID} to {newTime}");
                    }
                }

                // Optional: Persist changes if needed
                // await UpdateCartItemsInDatabase(cartItems);
            }
        }
        //public async Task Handle(OrderingSaleInvoiceFromOnlineNodeShopStage message)
        //{
        //    //await SetConnectionProperties();

        //    await bus.Send(new ChangeSaleInvoiceFromOnlineNodeShopStage()
        //    {
        //        ChangeSaleInvoiceStateItem = new ChangeSaleInvoiceStateItemDTO(message.SaleInvoiceID,0),
        //        ClientID = message.ClientID,
        //        NodeShopStage = message.NodeShopStage,
        //    });   
        //}
        public async Task Handle(ChangeSaleInvoiceFromOnlineNodeShopStage message)
        {
            Console.WriteLine($"[ChangeSaleInvoice] Received message for SaleInvoiceID: {message.ChangeSaleInvoiceStateItem.SaleInvoiceID}");

            var saleInvoice = Data.SaleInvoices.Find(e => e.SaleInvoice.SaleInvoiceID == message.ChangeSaleInvoiceStateItem.SaleInvoiceID);
            if (saleInvoice == null)
            {
                Console.WriteLine($"[ChangeSaleInvoice] SaleInvoice not found for ID: {message.ChangeSaleInvoiceStateItem.SaleInvoiceID}");
                return;
            }

            await SetConnectionProperties();

            if (await mediator.Send(new ChangeSaleInvoiceStateCommand(message.ChangeSaleInvoiceStateItem)))
            {
                saleInvoice.SaleInvoice.OrderStateIndex = message.ChangeSaleInvoiceStateItem.OrderStateIndex;
                Console.WriteLine($"[ChangeSaleInvoice] OrderStateIndex updated to: {saleInvoice.SaleInvoice.OrderStateIndex}");
                Console.WriteLine($"saleInvoice.SaleInvoice.CustomerID updated to: {saleInvoice.SaleInvoice.CustomerID}");

                await Extensions.SocketService.SendMessageAsync("/NodeShope", new PointOfSaleWebSocketCustomerMessage
                {
                    CustomerID = saleInvoice.SaleInvoice.CustomerID,
                    Content = WebSocketMessageHelper.CreateWebSocketMessage("Update",
                    GetCustomerOrderDataSourceDataSourceName(), new { saleInvoice.SaleInvoice.SaleInvoiceID, saleInvoice.SaleInvoice.OrderStateIndex }),
                });
                await Extensions.SocketService.SendMessageAsync("/ClientNodeShope", new ClientNodeWebSocketMessage
                {
                    ClientID = message.ClientID,
                    ShopNodeID = message.NodeID,
                    Content = WebSocketMessageHelper.CreateWebSocketMessage("Update", GetCustomerOrderDataSourceDataSourceName(),
                        new { saleInvoice.SaleInvoice.SaleInvoiceID, saleInvoice.SaleInvoice.OrderStateIndex }),
                });
                Console.WriteLine($"[ChangeSaleInvoice] Sent WebSocket message for CustomerID: {saleInvoice.SaleInvoice.CustomerID}");
            }
            else
            {
                Console.WriteLine($"[ChangeSaleInvoice] Command execution failed for SaleInvoiceID: {message.ChangeSaleInvoiceStateItem.SaleInvoiceID}");
            }
        }
        public async Task Handle(DonePaidSaleInvoiceFromOnlineNodeShopStage message)
        {
            Console.WriteLine($"[DonePaidSaleInvoice] Received message for SaleInvoiceID: {message.SaleInvoiceID}");

            var saleInvoice = Data.SaleInvoices.Find(e => e.SaleInvoice.SaleInvoiceID == message.SaleInvoiceID);
            if (saleInvoice == null)
            {
                Console.WriteLine($"[DonePaidSaleInvoice] SaleInvoice not found for ID: {message.SaleInvoiceID}");
                return;
            }

            await SetConnectionProperties();

            if (!saleInvoice.SaleInvoice.IsPaid && await mediator.Send(new DonePaidSaleInvoiceCommand(message.SaleInvoiceID)))
            {
                saleInvoice.SaleInvoice.IsPaid = true;
                Console.WriteLine($"[DonePaidSaleInvoice] SaleInvoice marked as paid");

                await Extensions.SocketService.SendMessageAsync("/NodeShope", new PointOfSaleWebSocketCustomerMessage
                {
                    CustomerID = saleInvoice.SaleInvoice.CustomerID,
                    Content = WebSocketMessageHelper.CreateWebSocketMessage("Update", GetCustomerOrderDataSourceDataSourceName(),
                        new { saleInvoice.SaleInvoice.SaleInvoiceID, saleInvoice.SaleInvoice.IsPaid }),
                });

                await Extensions.SocketService.SendMessageAsync("/ClientNodeShope", new NodeWebSocketMessage
                {
                    ClientID = message.ClientID,
                    ShopNodeID = message.NodeID,
                    Content = WebSocketMessageHelper.CreateWebSocketMessage("Update", GetCustomerOrderDataSourceDataSourceName(),
                        new { saleInvoice.SaleInvoice.SaleInvoiceID, saleInvoice.SaleInvoice.IsPaid }),
                });
                Console.WriteLine($"[DonePaidSaleInvoice] Sent WebSocket message for CustomerID: {saleInvoice.SaleInvoice.CustomerID}");
            }
            else
            {
                Console.WriteLine($"[DonePaidSaleInvoice] Command failed or SaleInvoice is not marked as paid.");
            }
        }

        public async Task Handle(RequestSaleInvoiceWithItemsIntoOnlineNodeShopStage message)
        {

            await AddSaleInvoiceItems(message.SaleInvoiceWithItems, Guid.NewGuid(), true, new CustomerCartInfo(null),
                Guid.NewGuid(), Guid.NewGuid(), null, false);

        }
        public async Task Handle(PreparingSaleInvoiceFromOnlineNodeShopStage message)
        {
            var saleInvoiceWithItems = Data.SaleInvoices
                    .Find(e => e.SaleInvoice.SaleInvoiceID == message.SaleInvoiceID)
                    ?.SaleInvoiceItems;

            if (saleInvoiceWithItems == null || saleInvoiceWithItems.Count == 0)
                return;

            await PrepareSaleInvoiceItems(saleInvoiceWithItems);
        }
        public async Task Handle(AddSaleInvoiceItemIntoOnlineNodeShopStage message)
        {
            //var invoice = Data.SaleInvoices.Find(e => e.SaleInvoice.SaleInvoiceID == message.SaleInvoiceItem.SaleInvoiceID);
            //invoice.SaleInvoiceItems.Add(message.SaleInvoiceItem);

        }
        public async Task Handle(DeleteSaleInvoiceItemFromOnlineNodeShopStage message)
        {
            var targetItem = Data.CustomerCartItems.FirstOrDefault(e => e.CustomerCartItemID == message.CustomerCartItemID);
            if (targetItem == null)
                return;

            var cartId = targetItem.CartID;
            Data.CustomerCartItems.RemoveAll(e => e.CustomerCartItemID == message.CustomerCartItemID);

            await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage
            {
                CustomerID = message.CustomerID,
                Content = WebSocketMessageHelper.CreateWebSocketMessage("Delete", GetCustomerCartDataSourceDataSourceName(), message.CustomerCartItemID),
            });

            var hasItemsInSameCart = Data.CustomerCartItems.Any(e => e.CartID == cartId);

            if (hasItemsInSameCart)
            {
                var customerCartInfo = await CalculateCustomerCartInfo(message.CustomerCartID, message.IsFastWay,
                    message.UsingPoints, message.UsingCredit);
                await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage
                {
                    CustomerID = message.CustomerID,
                    Content = WebSocketMessageHelper.CreateWebSocketMessage("Update", GetCustomerCartInfoDataSourceDataSourceName(), customerCartInfo),
                });
            }
            else
            {
                await Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage
                {
                    CustomerID = message.CustomerID,
                    Content = WebSocketMessageHelper.CreateWebSocketMessage("Clear", GetCustomerCartInfoDataSourceDataSourceName(), new { cartID = targetItem.CartID }),
                });
            }
        }

        public async Task Handle(UpdateNodeMenuItemOnOnlionNodeShopStage message)
        {
            await SetConnectionProperties();

            // Find the index of the item to be deleted
            int index = Data.NodeMenuItems.FindIndex(item => item.NodeMenuItemID == message.NodeMenuItemID);
            Console.WriteLine("==============================UpdateNodeMenuItemOnOnlionNodeShopStage===========================");
            Console.WriteLine("nodemenuitem index=======================================================================>:" + index);
            // Ensure the item was found
            if (index != -1)
            {
                Data.NodeMenuItems[index] = await mediator.Send(new GetNodeMenuItemQuery(message.NodeMenuItemID));

                await Extensions.SocketService.SendMessageAsync("/NodeShope", new PointOfSaleWebSocketMessage()
                {
                    ShopNodeID = Data.NodeID,
                    //LanguageID = Data.NodeShopStage.LanguageID,
                    Content = WebSocketMessageHelper.CreateWebSocketMessage("Update", "nodeMenuItemID", new BaseShopNodeMenuItemDTOView()
                    {
                        NodeMenuItemID = Data.NodeMenuItems[index].NodeMenuItemID,
                        NumberOfDislikes = Data.NodeMenuItems[index].NumberOfDislikes,
                        NumberOfLikes = Data.NodeMenuItems[index].NumberOfLikes,
                        NumberOfOrders = Data.NodeMenuItems[index].NumberOfOrders,
                        NumberOfReviews = Data.NodeMenuItems[index].NumberOfReviews,
                        Price = Data.NodeMenuItems[index].Price,
                        Rate = Data.NodeMenuItems[index].Rate,
                        Discount = Data.NodeMenuItems[index].Discount,
                        IsAvailable = Data.NodeMenuItems[index].IsAvailable,
                        RewardPoints = Data.NodeMenuItems[index].RewardPoints,

                    }
                    //ShopNodeRepository = 
                  ),

                });
                await bus.Send(new UpdateCustomerCartNodeMenuItemOnOnlionNodeShopStage()
                {
                    NodeID = message.NodeID,
                    ClientID = message.ClientID,
                    NodeMenuItemID = message.NodeMenuItemID,
                });

            }
        }
        public async Task Handle(UpdateCustomerCartNodeMenuItemOnOnlionNodeShopStage message)
        {
            await SetConnectionProperties();

            int index = Data.NodeMenuItems.FindIndex(item => item.NodeMenuItemID == message.NodeMenuItemID);
            var customerCartItem = Data.CustomerCartItems.Find(item => item.NodeMenuItemID == message.NodeMenuItemID);

            if (customerCartItem != null && index != -1)
            {
                var updatedNodeMenuItem = await mediator.Send(new GetNodeMenuItemQuery(message.NodeMenuItemID));
                Data.NodeMenuItems[index] = updatedNodeMenuItem;





                // Send to all connected customer sessions in parallel
                Console.WriteLine($"Data.CustomerCartItems:{Newtonsoft.Json.JsonConvert.SerializeObject(Data.CustomerCartItems)}");
                var tasks = Data.CustomerCartItems
             .Select(cartItem => Extensions.SocketService.SendMessageAsync("/NodeShope", new CustomerCartWebSocketMessage
             {
                 CustomerID = cartItem.CustomerID,
                 Content = WebSocketMessageHelper.CreateWebSocketMessage(
                     "Update",
                     GetCustomerCartDataSourceDataSourceName(),
                     new CartItemsDTOView()
                     {
                         NodeMenuItemID = cartItem.NodeMenuItemID,
                         CustomerCartItemID = cartItem.CustomerCartItemID,
                         CustomerID = cartItem.CustomerID,
                         IsAvailable = updatedNodeMenuItem.IsAvailable,
                         RewardPoints = cartItem.RewardPoints,
                         Quantity = cartItem.Quantity,
                         Price = cartItem.Price,
                         Note = cartItem.Note,
                         NodeMaxDistanceID = cartItem.NodeMaxDistanceID,
                         NodeID = cartItem.NodeID,
                         IsDeleted = cartItem.IsDeleted,
                         AddedTime = cartItem.AddedTime,
                         CartID = cartItem.CartID,
                         CartOpenTime = cartItem.CartOpenTime,
                         CustomerAddressLocationID = cartItem.CustomerAddressLocationID,
                         Discount = cartItem.Discount,
                         ItemImage = updatedNodeMenuItem.ItemImage,
                         MenuItemDescription = updatedNodeMenuItem.MenuItemDescription,
                         MenuItemID = cartItem.MenuItemID,
                         MenuItemName = updatedNodeMenuItem.MenuItemName,
                         TaxAmount = updatedNodeMenuItem.TaxAmount,

                     }
                 )
             }));

                await Task.WhenAll(tasks);

            }
        }

        public async Task Handle(UpdateCustomerInteractionNodeMenuItemOnOnlionNodeShopStage message)
        {

            Console.WriteLine("PointOfSaleWebSocketCustomerMessage:");
            await Extensions.SocketService.SendMessageAsync("/NodeShope", new PointOfSaleWebSocketCustomerMessage()
            {
                ShopNodeID = Data.NodeID,
                //LanguageID = Data.NodeShopStage.LanguageID,
                Content = WebSocketMessageHelper.CreateWebSocketMessage("Update", "nodeMenuItemID", message.NodeMenuItemsUserInteraction),
                CustomerID = message.CustomerID,



            });
        }
        public async Task Handle(UpdateCustomerFavNodeMenuItemOnOnlionNodeShopStage message)
        {

            Console.WriteLine("PointOfSaleWebSocketCustomerMessage:");

            await Extensions.SocketService.SendMessageAsync("/NodeShope", new PointOfSaleWebSocketCustomerMessage()
            {
                ShopNodeID = Data.NodeID,
                //LanguageID = Data.NodeShopStage.LanguageID,
                Content = WebSocketMessageHelper.CreateWebSocketMessage("Update", "nodeMenuItemID", message.NodeMenuItemsUserFav),
                CustomerID = message.CustomerID,
            });
            if (message.NodeMenuItemsUserFav.IsFav)
            {
                await SetConnectionProperties();
                routeAuthenticationAndAuthorization.UserID = message.UserID;
                headerTools.SchemaName = message.CustomerRequestLanguageName;
                var item = await mediator.Send(new GetNodeMenuItemQuery(message.NodeMenuItemID));
                await Extensions.SocketService.SendMessageAsync("/NodeShope", new PointOfSaleWebSocketCustomerMessage()
                {
                    ShopNodeID = Data.NodeID,
                    //LanguageID = Data.NodeShopStage.LanguageID,
                    Content = WebSocketMessageHelper.CreateWebSocketMessage("Insert", "customerFavNodeMenuItems", item),
                    CustomerID = message.CustomerID,
                });
            }
            else
                await Extensions.SocketService.SendMessageAsync("/NodeShope", new PointOfSaleWebSocketCustomerMessage()
                {
                    ShopNodeID = Data.NodeID,
                    //LanguageID = Data.NodeShopStage.LanguageID,
                    Content = WebSocketMessageHelper.CreateWebSocketMessage("Delete", "customerFavNodeMenuItems", message.NodeMenuItemID),
                    CustomerID = message.CustomerID,
                });

        }
        public async Task Handle(ActiveNodeMenuItemOnOnlionNodeShopStage message)
        {
            //await SetConnectionProperties();
            if (message.IsActive)
            {
                //Console.WriteLine("message.IsAvailable:" + message.IsAvailable);
                await bus.Send(new AddNewNodeMenuItemIntoOnlineNodeShopStage()
                {
                    ClientID = message.ClientID,
                    NodeID = message.NodeID,
                    NodeMenuItemID = message.NodeMenuItemID,


                });
            }
            else
            {
                int index = Data.NodeMenuItems.FindIndex(item => item.NodeMenuItemID == message.NodeMenuItemID);
                Console.WriteLine("index:" + index);
                // Ensure the item was found
                if (index != -1)
                {
                    Data.NodeMenuItems[index].IsActive = message.IsActive;
                    if (!message.IsActive)
                        await Extensions.SocketService.SendMessageAsync("/NodeShope", new PointOfSaleWebSocketMessage()
                        {
                            ShopNodeID = Data.NodeID,
                            //LanguageID = Data.NodeShopStage.LanguageID,
                            Content = WebSocketMessageHelper.CreateWebSocketMessage("Delete", "nodeMenuItemID", message.NodeMenuItemID),

                        });
                }
            }
            // Find the index of the item to be deleted

        }
        //public async Task Handle(UpdateItemFromOnlineNodeShopStage message)
        //{
        //    await SetConnectionProperties();
        //    Data.NodeMenuItems[Data.NodeMenuItems.FindIndex(item => item.MenuItemID == message.MenuItemID)] =
        //        (await mediator.Send(new GetNodeMenuItemQuery(message.MenuItemID)));
        //}
        public async Task Handle(AddNewItemContentIntoOnlineNodeShopStage message)
        {
            await SetConnectionProperties();
            Data.MenuItemContents.Add(message.MenuItemContent);
        }
        public async Task Handle(DeleteItemContentFromOnlineNodeShopStage message)
        {
            // Set connection properties before performing the operation
            await SetConnectionProperties();

            // Find the index of the item to be deleted
            int itemContentIndex = Data.MenuItemContents.FindIndex(item => item.MenuItemContentID == message.MenuItemContentID);

            // Ensure the item was found
            if (itemContentIndex != -1)
            {
                Data.MenuItemContents.RemoveAt(itemContentIndex);
            }

        }

        public async Task Handle(ShowItemInOnlineNodeShopStage message)
        {
            await SetConnectionProperties();
            Data.NodeMenuItems[Data.NodeMenuItems.FindIndex(item => item.NodeMenuItemID == message.NodeMenuItemID)].IsAvailable = message.Show;
        }

        decimal GetCartMenuItemQuantities(Guid menuItemID)
        {
            return Data.CustomerCartItems == null ? 0 : Data.CustomerCartItems
                //.Where(e=> )
                .Where(e => e.MenuItemID == menuItemID && (DateTime.UtcNow - e.AddedTime).TotalMinutes < 10)
                .Sum(e => e.Quantity);
        }
        bool CheckMenuItemStoreQuantity(Guid? storeID, Guid menuItemID, decimal checkingQuantity)
        {
            var cartQuantity = GetCartMenuItemQuantities(menuItemID);
            var checkedQuantity = checkingQuantity + cartQuantity;

            // Check if the store has enough stock for each product
            if (Data.MenuItemContents != null)
                foreach (var requiredProduct in Data.MenuItemContents.Where(e => e.MenuItemID == menuItemID))
                {
                    var availableQuantity = Data.StoreProduct
                .Where(sp => (storeID == null || sp.StoreID == storeID) && sp.ProductID == requiredProduct.ProductID && requiredProduct.IsMainContent)
                .Sum(sp => (decimal?)sp.ProductQuantity - (decimal?)sp.LockedQuantities) ?? 0; // Sum available stock and handle null

                    if (availableQuantity < requiredProduct.ProductQuantity * checkedQuantity)
                    {
                        return false; // If any product is short, return false
                    }
                }

            return true; // All products are available in required quantity
        }

        public async Task Handle(GetOnlineNodeShopStage message)
        {
            var correlationId = MessageContext.Current.Headers["CorrelationId"];

            // Try to get the TaskCompletionSource for this correlation ID
            if (shopNodeMenuItemDTOViewResponseTracker.TryGet(correlationId, out var tcs))
            {


                // Set the result and remove the tracker
                var query = (from menuItem in Data.MenuItems
                             join attribute in Data.MenuItemAttributeValues
                             on menuItem.MenuItemID equals attribute.MenuItemID into menuItemAttrs
                             from attr in menuItemAttrs.DefaultIfEmpty()
                             join nodeMenuItem in Data.NodeMenuItems
                             on menuItem.MenuItemID equals nodeMenuItem.MenuItemID
                             where CheckMenuItemStoreQuantity(menuItem.MenuItemID, menuItem.MenuItemID, 0)
                             select new MenuItemDTOView
                             {
                                 // CanCancel = true,

                             });

                // Step 2: Apply filters dynamically using the service
                // var predicate = query.ApplyFilters(query, new List<Filter>());

                // Step 3: Apply the predicate and materialize the query
                var filteredItems = query;
                //var predicate = filterService.ApplyFilters( filteredItems,new List<Filter>());
                //filteredItems.Where(predicate);
                tcs.SetResult(Data.NodeMenuItems);
                // ResponseTracker<List<ShopNodeMenuItemDTOView>>.Remove(correlationId);
            }
            else
            {
                Console.WriteLine($"No TaskCompletionSource found for CorrelationId: {correlationId}");
            }
            //await bus.Reply(Data.NodeMenuItems);
        }
        public async Task Handle(SetCustomerInfoShopStage message)
        {
            var customerCart = Data.CustomerCartItems
            .Where(e => e.CustomerCartID == message.CustomerCartID)
            .FirstOrDefault();

            if (customerCart != null)
            {
                customerCart.CustomerAddressLocationID = message.CustomerAddressLocationID;
                customerCart.NodeMaxDistanceID = message.NodeMaxDistanceID;
                customerCart.NodeID = message.NodeID;

            }
        }
        public async Task Handle(CheckItemInOnlineNodeShopStage message)
        {
            if (!MessageContext.Current.Headers.TryGetValue("CorrelationId", out var correlationId))
            {
                Console.WriteLine("CorrelationId header is missing.");
                return;
            }

            Console.WriteLine("before CheckItemInOnlineNodeShopStage.");
            // Try to get the TaskCompletionSource for this correlation ID
            if (booleanEntityResponseTracker.TryGet(correlationId, out var tcs))
            {
                Console.WriteLine("CheckItemInOnlineNodeShopStage.");
                var quantity = message.CartItem.Quantity;
                var customerCart = Data.CustomerCartItems.FindAll(e => e.CustomerCartID == message.CustomerCartID);
                if (customerCart != null)
                {
                    var customerCartItem = customerCart.Find(e => e.NodeMenuItemID == message.CartItem.NodeMenuItemID && (DateTime.UtcNow - e.AddedTime).TotalMinutes < 10);
                    if (customerCartItem != null)
                        quantity -= customerCartItem.Quantity;
                }
                var menuItemID = Data.NodeMenuItems.Find(e => e.NodeMenuItemID == message.CartItem.NodeMenuItemID).MenuItemID;
                bool result =
                       CheckMenuItemStoreQuantity(message.StoreID, menuItemID, quantity); // Ensure this method returns a bool
                tcs.SetResult(new BooleanEntity() { Value = result, MessageEnteredBusLevel = 2 });
            }
            else
            {
                Console.WriteLine($"No TaskCompletionSource found for CorrelationId: {correlationId}");
            }

            // await bus.Reply(Data.NodeMenuItems); // Uncomment if needed
        }
        public async Task Handle(GetCustomerCartInOnlineNodeShopStage message)
        {
            if (!MessageContext.Current.Headers.TryGetValue("CorrelationId", out var correlationId))
            {
                Console.WriteLine("CorrelationId header is missing.");
                return;
            }
            Console.WriteLine("before GetCustomerCartInOnlineNodeShopStage.");
            // Try to get the TaskCompletionSource for this correlation ID
            if (customerCartItemsResponseTracker.TryGet(correlationId, out var tcs))
            {
                Console.WriteLine("GetCustomerCartInOnlineNodeShopStage.");
                var entities =
                       Data.CustomerCartItems.FindAll(e => e.CustomerCartID == message.CustomerCartID); // Ensure this method returns a bool
                tcs.SetResult(entities ?? new List<CustomerCartItems>());

            }
            else
            {
                Console.WriteLine($"No TaskCompletionSource found for CorrelationId: {correlationId}");
            }

            // await bus.Reply(Data.NodeMenuItems); // Uncomment if needed
        }

        public async Task Handle(GetCustomerCartInfoInOnlineNodeShopStage message)
        {
            await SetConnectionProperties();
            if (!MessageContext.Current.Headers.TryGetValue("CorrelationId", out var correlationId))
            {
                Console.WriteLine("CorrelationId header is missing.");
                return;
            }
            Console.WriteLine("before GetCustomerCartInOnlineNodeShopStage.");
            // Try to get the TaskCompletionSource for this correlation ID
            if (customerCartInfoResponseTracker.TryGet(correlationId, out var tcs))
            {
                Console.WriteLine("GetCustomerCartInOnlineNodeShopStage.");
                //var otherPayments = Data.OtherPaymentsDTOView.FirstOrDefault(e => e.Key == message.CustomerCartID).Value;
                tcs.SetResult(await CalculateCustomerCartInfo(message.CustomerCartID, message.IsFastWay, message.UsingPoints, message.UsingCredit));
                //tcs.SetResult(new CustomerCartInfo()
                //{
                //    PersonID=message.CustomerID,

                //});

            }
            else
            {
                Console.WriteLine($"No TaskCompletionSource found for CorrelationId: {correlationId}");
            }

            // await bus.Reply(Data.NodeMenuItems); // Uncomment if needed
        }


        public async Task Handle(LockStoreProductOnOnlionNodeShopStage message)
        {
            var correlationId = MessageContext.Current.Headers["CorrelationId"];
            //var result = (Data.Stores == null) || !Data.Stores.Contains(message.LockStoreProduct.StoreID);
            //if (!result)
            //{
            //    var lockState = message.LockStoreProduct.LockState ? 1 : -1;
            //    var product = Data.StoreProducts.Find(e => e.StorePartitionID == message.LockStoreProduct.StorePartitionID &&
            //    e.ProductID == message.LockStoreProduct.ProductID && e.ExpiredDate == message.LockStoreProduct.ExpiredDate);
            //    product.LockedQuantities += lockState * message.LockStoreProduct.ProductQuantity;
            //    product.ProductQuantity -= lockState * message.LockStoreProduct.ProductQuantity;
            //    result = true;
            //}

            var lockState = message.LockStoreProduct.LockState ? 1 : -1;
            var product = Data.StoreProduct.Find(e => e.StorePartitionID == message.LockStoreProduct.StorePartitionID &&
            e.ProductID == message.LockStoreProduct.ProductID && e.ExpiredDate == message.LockStoreProduct.ExpiredDate);
            if (product != null)
            {
                product.LockedQuantities += lockState * message.LockStoreProduct.ProductQuantity;
                //product.ProductQuantity -= lockState * message.LockStoreProduct.ProductQuantity;
            }

            var result = true;

            // Try to get the TaskCompletionSource for this correlation ID
            if (booleanEntityResponseTracker.TryGet(correlationId, out var tcs))
            {
                // Set the result and remove the tracker
                tcs.SetResult(new BooleanEntity() { Value = result });
                //ResponseTracker<BooleanEntity>.Remove(correlationId);
            }
            else
            {
                Console.WriteLine($"No TaskCompletionSource found for CorrelationId: {correlationId}");
            }
            //await bus.Reply(Data.NodeMenuItems);
        }
        public async Task Handle(StoreProductOnOnlionNodeShopStage message)
        {
            var correlationId = MessageContext.Current.Headers["CorrelationId"];
            //var result = (Data.Stores == null) || !Data.Stores.Contains(message.StoreProduct.StoreID);
            //if (!result)
            //{
            //    var product = Data.StoreProducts.Find(e => e.StorePartitionID == message.StoreProduct.StorePartitionID &&
            //    e.ProductID == message.StoreProduct.ProductID && e.ExpiredDate == message.StoreProduct.ExpiredDate);
            //    product.ProductQuantity += message.StoreProduct.ProductQuantity;
            //    result = true;
            //}
            var allocations = AllocateProductByExpiry(message.StoreProduct.ProductID, 25, Data.StoreProduct);

            foreach (var alloc in allocations)
            {
                Console.WriteLine($"Take {alloc.QuantityTaken} from Partition {alloc.StorePartitionID}, Expiring: {alloc.ExpiredDate}");

                // Then use this to deduct:
                UpdateStoreQuantity(message.StoreProduct.ProductID, alloc.StorePartitionID, alloc.ExpiredDate, alloc.QuantityTaken);
            }
            var result = true;
            // Try to get the TaskCompletionSource for this correlation ID
            if (booleanEntityResponseTracker.TryGet(correlationId, out var tcs))
            {
                // Set the result and remove the tracker
                tcs.SetResult(new BooleanEntity() { Value = result });
                //ResponseTracker<BooleanEntity>.Remove(correlationId);
            }
            else
            {
                Console.WriteLine($"No TaskCompletionSource found for CorrelationId: {correlationId}");
            }
            //await bus.Reply(Data.NodeMenuItems);
        }
        public async Task Handle(AddOrEditStandardVehicleDimensionsIntoOnlineNodeShopStage message)
        {
            Data.StandardVehicleDimensions = message.StandardVehicleDimensions;
        }
        public List<ProductAllocation> AllocateProductByExpiry(Guid productID, decimal requiredQuantity, List<StoreProductDTO> storeProducts)
        {
            var sortedProducts = storeProducts
                .Where(p => p.ProductID == productID && p.ProductQuantity > 0)
                .OrderBy(p => p.ExpiredDate)
                .ToList();

            var result = new List<ProductAllocation>();
            AllocateRecursive(requiredQuantity, sortedProducts, result);
            return result;
        }
        private void AllocateRecursive(decimal remainingQuantity, List<StoreProductDTO> availableProducts, List<ProductAllocation> result)
        {
            if (remainingQuantity <= 0 || availableProducts.Count == 0)
                return;

            var current = availableProducts[0];
            var takeQuantity = decimal.Min(remainingQuantity, current.ProductQuantity);

            result.Add(new ProductAllocation
            {
                StorePartitionID = current.StorePartitionID,
                ExpiredDate = current.ExpiredDate,
                QuantityTaken = takeQuantity,
                ProductID = current.ProductID,
            });

            // Update the product's quantity in case you want to reflect the change
            current.ProductQuantity -= takeQuantity;

            // Continue with the remaining quantity
            AllocateRecursive(remainingQuantity - takeQuantity, availableProducts.Skip(1).ToList(), result);
        }
        private void UpdateStoreQuantity(Guid productID, Guid storePartitionID, DateTime? expiredDate, decimal productQuantity)
        {
            var product = Data.StoreProduct.Find(e => e.StorePartitionID == storePartitionID &&
                e.ProductID == productID && e.ExpiredDate == expiredDate);
            if (product != null)
                product.ProductQuantity += productQuantity;
        }

       


    }
}
