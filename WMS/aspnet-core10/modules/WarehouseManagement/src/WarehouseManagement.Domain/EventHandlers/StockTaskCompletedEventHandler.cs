using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus.Distributed;
using WarehouseManagement.StockTasks.Aggregates;
using WarehouseManagement.StorageBoxs;

namespace WarehouseManagement.EventHandlers
{
    public class StockTaskCompletedEventHandler : IDistributedEventHandler<StockTaskCompletedEto>,
         ITransientDependency
    {
        private readonly IDistributedEventBus _eventBus;
        private readonly StorageBoxManager _storageBoxManager;

        public StockTaskCompletedEventHandler(IDistributedEventBus eventBus, StorageBoxManager storageBoxManager)
        {
            _eventBus = eventBus;
            _storageBoxManager = storageBoxManager;
        }

        public async Task HandleEventAsync(StockTaskCompletedEto eventData)
        {
            Console.WriteLine(eventData.StockTaskId);
            //throw new NotImplementedException();
        }
        //public async Task HandleEventAsync(PaymentRequestCompletedEto eventData)
        //{
        //    if (!int.TryParse(eventData.OrderId, out var orderId))
        //    {
        //        throw new BusinessException(OrderingServiceErrorCodes.OrderIdIdNotint);
        //    }

        //    var acceptedOrder = await _orderManager.AcceptOrderAsync(
        //        orderId, eventData.PaymentRequestId, eventData.State.ToString()
        //    );

        //    await _eventBus.PublishAsync(new OrderAcceptedEto
        //    {
        //        Items = eventData.Products.Select(MapProductToOrderItem).ToList(),
        //        PaymentStatus = acceptedOrder.PaymentStatus,
        //        Buyer = new BuyerEto
        //        {
        //            BuyerId = acceptedOrder.Buyer.Id,
        //            BuyerEmail = acceptedOrder.Buyer.Email,
        //            BuyerName = acceptedOrder.Buyer.Name
        //        },
        //        OrderId = acceptedOrder.Id
        //    });
        //}

        //private static OrderItemEto MapProductToOrderItem(PaymentRequestProductEto arg)
        //{
        //    return new OrderItemEto
        //    {
        //        Units = arg.Quantity,
        //        ProductId = int.Parse(arg.ReferenceId)
        //    };
        //}


    }
}
