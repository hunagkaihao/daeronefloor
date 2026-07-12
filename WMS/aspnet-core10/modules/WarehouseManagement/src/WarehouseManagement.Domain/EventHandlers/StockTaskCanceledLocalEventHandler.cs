using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus;
using Volo.Abp.EventBus.Distributed;
using WarehouseManagement.IOControls;
using WarehouseManagement.StockTasks;
using WarehouseManagement.StockTasks.Aggregates;
using WarehouseManagement.StorageBoxs;

namespace WarehouseManagement.EventHandlers
{
    public class StockTaskCanceledLocalEventHandler : ILocalEventHandler<StockTaskCanceledEto>,
         ITransientDependency
    {
        private readonly IDistributedEventBus _eventBus;
        private readonly StorageBoxManager _storageBoxManager;
        private readonly StockTaskManager _stockTaskManager;

        public StockTaskCanceledLocalEventHandler(IDistributedEventBus eventBus, StorageBoxManager storageBoxManager,StockTaskManager stockTaskManager)
        {
            _eventBus = eventBus;
            _storageBoxManager = storageBoxManager;
            _stockTaskManager = stockTaskManager;
        }

        public async Task HandleEventAsync(StockTaskCanceledEto eventData)
        {
            //var stockTask = await _stockTaskManager.FindByIdAsync(eventData.StockTaskId);
            //if (eventData.ManageTypeCode == StockTasks.ManageType.NPFullStockIn)
            //{
            //   await _storageBoxManager.UpdateStockCellAsync(eventData.StockBarcode, eventData.EndCellId);
            //}
            //if (eventData.ManageTypeCode == ManageType.NpFullStockOut 
            //    || eventData.ManageTypeCode == ManageType.NPSortStockOut
            //    || eventData.ManageTypeCode == ManageType.EmptyStockOut
            //    || eventData.ManageTypeCode == ManageType.HpAnnualCheckDown)
            //{
            //    await _storageBoxManager.UpdateOutStockCellAsync(eventData.StockBarcode, eventData.StartCellId, stockTask.Details);
            //}
            //Console.WriteLine(eventData.StockTaskId);
        }
        //public async Task HandleEventAsync(PaymentRequestCanceledEto eventData)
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
