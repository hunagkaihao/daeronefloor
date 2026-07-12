using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using WarehouseManagement.Goodss.Aggregates;
using WarehouseManagement.StockTasks;
using WarehouseManagement.StorageBoxs.Dto;

namespace WarehouseManagement.StorageBoxs.Aggregates
{
    public class StorageBox : FullAuditedAggregateRoot<int>, IMultiTenant
    {
        /// <summary>
        /// 托盘、料箱表
        /// </summary>
        private StorageBox()
        {
            Details = new List<StorageBoxDetail>();
        }
        public StorageBox(string storageBoxBarcode, string ctnrTyp = "0")
        {
            //Id = id;
            StorageBoxBarcode = storageBoxBarcode;
            CtnrTyp = ctnrTyp;
            Details = new List<StorageBoxDetail>();
        }

        public void Update(string storageBoxBarcode)
        {
            StorageBoxBarcode = storageBoxBarcode;
        }

        public void SetCell(int cellId)
        {
            CellId = cellId;
            Log.Warning($"Box:{this.StorageBoxBarcode} is SetCell Cell:{cellId}。Method：{System.Reflection.MethodBase.GetCurrentMethod().Name}");
        }
        /// <summary>
        /// 托盘、料箱条码
        /// </summary>
        [Required]
        public string StorageBoxBarcode { get; set; }
        /// <summary>
        /// 托盘满空标识
        /// 0，空，1满
        /// </summary>
        public string FullFlag { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string StorageBoxRemark { get; set; }
        /// <summary>
        /// CTU容器类型
        /// </summary>
        public string CtnrTyp { get; set; }
        /// <summary>
        /// 库位ID
        /// </summary>
        public int CellId { get; protected set; }
        /// <summary>
        /// 库位规格
        /// 暂时无用
        /// </summary>
        public string CellModel { get; set; }
        /// <summary>
        /// 组盘ID 暂时未用
        /// </summary>
        public int? GoodsTemplateId { get; set; }
        /// <summary>
        /// 托盘重量
        /// </summary>
        public decimal SumWeight { get; set; }
        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
        /// <summary>
        /// 料箱存储明细
        /// </summary>
        public List<StorageBoxDetail> Details { get; private set; }


        public List<StorageBoxGoods> Goodss { get; private set; }

        //达尔添加物料明细
        public void AddDetail(int goodsId, string goodsName, string goodsCode, int goodsNumber, decimal quantity, string goodsProperty1, string goodsProperty2
            ,string materialStatus, string processStatus
            )
        {


            Details.Add(new StorageBoxDetail(Id, goodsId,goodsName, goodsCode, goodsNumber, quantity, goodsProperty1, goodsProperty2 
                ,materialStatus, processStatus
                ));
        }
        public void AddDetail(int goodsId, decimal quantity, string goodsBatchNo, int planListId, string goodsProperty1, string remark)
        {
            Details.Add(new StorageBoxDetail(Id, goodsId, quantity, goodsBatchNo, planListId, goodsProperty1, remark));
        }



        public void RemoveDetail(int storageBoxDetailId)
        {
            var detail = Details.FirstOrDefault(item => item.Id == storageBoxDetailId);
            if (null == detail)
            {
                //throw new DataDictionaryDomainException(message: "数据字典项不存在");
            }

            Details.Remove(detail);
        }
        /// <summary>
        /// 入库完成时合并物料，更新状态
        /// </summary>
        /// <param name="storageBoxDetailId"></param>
        public void MergeDetail(StorageBoxDetail storageBoxDetail)
        {
            if (storageBoxDetail.StorageListStatus == 0)
            {
                var detail = Details.FirstOrDefault(item => item.GoodsId == storageBoxDetail.GoodsId & item.StorageListStatus == 1
                & item.PlanListId == 0);
                if (null == detail)
                {
                    //更新状态为已组盘
                    storageBoxDetail.PlanListId = 0;
                    storageBoxDetail.StorageListStatus = 1;
                }
                else
                {
                    //合并物料数量
                    storageBoxDetail.Quantity = detail.Quantity + storageBoxDetail.Quantity;
                    //移除重复物料
                    Details.Remove(storageBoxDetail);
                }
            }
        }

        public void AddGoods(int storageBoxId, int goodsId, decimal quantity, string remark)
        {
            if (Goodss.Any(e => e.StorageBoxId == storageBoxId & e.GoodsId == goodsId))
            {
                //throw new DataDictionaryDomainException(message: "数据字典项已存在");
            }
            Goodss.Add(new StorageBoxGoods(storageBoxId, goodsId, quantity, remark));
        }

        public void RemoveGoods(int storageBoxId, int goodsId)
        {
            var goods = Goodss.FirstOrDefault(item => item.StorageBoxId == storageBoxId & item.GoodsId == goodsId);
            if (null == goods)
            {
                //throw new DataDictionaryDomainException(message: "数据字典项不存在");
            }
            Goodss.Remove(goods);
        }

        public static implicit operator StorageBox(StorageBoxDto v)
        {
            throw new NotImplementedException();
        }
    }
}
