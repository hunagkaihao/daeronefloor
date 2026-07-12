using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.Uow;
using WarehouseManagement.Cells;
using WarehouseManagement.IOControls;
using WarehouseManagement.StockTasks;
using WarehouseManagement.StockTasks.Aggregates;
using WarehouseManagement.StorageBoxs;
using WarehouseManagement.TaskHiss;

namespace WarehouseManagement.EventHandlers
{
    public class StockTaskCanceledHisLocalEventHandler : ILocalEventHandler<StockTaskCanceledEto>,
         ITransientDependency
    {
        private readonly IDistributedEventBus _eventBus;
        private readonly StockTaskManager _stockTaskManager;
        private readonly TaskHisManager _taskHisManager;
        private readonly IOControlManager _iOControlManager;
        private readonly CellManager _cellManager;

        public StockTaskCanceledHisLocalEventHandler(IDistributedEventBus eventBus, StockTaskManager stockTaskManager,
            TaskHisManager taskHisManager, IOControlManager iOControlManager,CellManager cellManager)
        {
            _eventBus = eventBus;
            _stockTaskManager = stockTaskManager;
            _taskHisManager= taskHisManager;
            _iOControlManager = iOControlManager;
            _cellManager = cellManager;
        }
        [UnitOfWork]
        public async Task HandleEventAsync(StockTaskCanceledEto eventData)
        {
            var stockTask = await _stockTaskManager.FindByIdAsync(eventData.StockTaskId);
            //删除控制任务
            await _iOControlManager.CancelDeleteByTaskIdAsync(eventData.StockTaskId, stockTask);
            //解锁库位
            await _cellManager.SetAsEnableAsync((int)stockTask.StartCellId);
            await _cellManager.SetAsEnableAsync((int)stockTask.EndCellId);

            ////任务取消时处理库存
            //CancleHandleStockIn(manage);

            //更新任务状态为取消
            //if (stockTask.ManageStatus != ManageStatus.TaskDeleteRequest)
            //{
            //    await _stockTaskManager.SetAsStatusAsync(eventData.StockTaskId, ManageStatus.Cancel);
            //}
            //创建历史记录
            await _taskHisManager.CreateAsync(stockTask, stockTask.Details);

            //删除管理任务
            await _stockTaskManager.DeleteAsync(eventData.StockTaskId);
            ////记录日志
            //_logger.Warn("用户:" + _userManager.GetUserById(_session.GetUserId()).UserName + "  进行了任务取消，任务ID：" + mainId.ToString() + "  方法名:" + System.Reflection.MethodBase.GetCurrentMethod().Name);
            //return true;
            //Console.WriteLine(eventData.StockTaskId);
            //_taskHisManager.
            //throw new NotImplementedException();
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
