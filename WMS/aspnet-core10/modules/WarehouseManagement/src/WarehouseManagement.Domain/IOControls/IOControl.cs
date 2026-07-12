using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Validation;
using WarehouseManagement.StockTasks.Aggregates;

namespace WarehouseManagement.IOControls
{
    public class IOControl : CreationAuditedEntity<int>
    {
        private IOControl()
        {
            SetIntProperties();

        }
        public IOControl(StockTask stockTask, string startCellCode, string endCellCode)
        {
            SetIntProperties();
            SetProperties(stockTask, startCellCode, endCellCode); 

        }
        public void Update(string cellCode, string cellType)
        {
            //SetProperties(cellCode, cellType);
        }
        public void SetProperties(StockTask stockTask, string startCellCode,string endCellCode)
        {
            ////任务类型
            //ManageType manageType = _manageTypeRepository.GetAll().Where(a => a.ManageTypeCode == manage.ManageTypeCode).FirstOrDefault();
            ////终止库位

            //Cell endCell = _storageManager.GetCellById(manage.EndCellId);
            //Cell startCell = _storageManager.GetCellById(manage.StartCellId);
            //仓库
            //Warehouse wareHouse = _storageManager.GetWareByRfid(startCell.WarehouseId);
            RelativeControlId = -1;
            ManageId = stockTask.Id;
            //优先级
            ControlTaskLevel1 = stockTask.ManageLevel;

            //起始位置
            StartDeviceCode = startCellCode;
            //终止位置
            EndDeviceCode = endCellCode;
            ////1.入库 2.出库  3.移库
            //ControlTaskType = Convert.ToInt32(stockTask.ManageTypeInout);
            //托盘条码
            StockBarcode = stockTask.StockBarcode;
            ManageTaskType = stockTask.ManageTypeCode.ToString();
            //StartWarehouseCode = wareHouse.WarehouseCode;
            //EndWarehouseCode = wareHouse.WarehouseCode;
            //默认情况下同步至wcs
            SyncFlag = 1;
            //告诉wcs送至哪个取货点
            InFetchPoint = stockTask.ManageLaneWay;


        }
        /// <summary>
        /// 设置初始属性
        /// </summary>
        public void SetIntProperties()
        {

        }

        public int RelativeControlId { get; set; }
        public int ManageId { get; set; }
        public string CellGroup { get; set; }
        public string StockBarcode { get; set; }
        public string PreControlStatus { get; set; }
        public ControlType ControlTaskType { get; set; }
        public string ControlTaskLevel1 { get; set; }
        public string ControlTaskLevel2 { get; set; }
        public string StartWarehouseCode { get; set; }
        public string EndWarehouseCode { get; set; }
        public string StartDeviceCode { get; set; }
        public string EndDeviceCode { get; set; }
        public ControlStatus ControlStatus { get; set; }
        public string ErrorText { get; set; }
        public string ControlBeginTime { get; set; }
        public string ControlEndTime { get; set; }
        public string ControlRemark { get; set; }
        public string ManageTaskType { get; set; }
        public int SyncFlag { get; set; }
        public int RearOrFar { get; set; }
        public string InFetchPoint { get; set; }
    }
}
