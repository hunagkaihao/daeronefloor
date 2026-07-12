using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using WarehouseManagement.Goodss;

namespace WarehouseManagement.Shelfs.Aggregates
{
    public class Shelf :   FullAuditedAggregateRoot<int>, IMultiTenant
    {
        /// <summary>
        /// 料架表
        /// </summary>
        private Shelf()
        {
            //Details = new List<ShelfDetail>();
        }
        public Shelf(string shelfCode,int maxLayerCount, string shelfRemark=null)
        {
            SetProperties(shelfCode,maxLayerCount,shelfRemark);
            SetAsEnable();
            Details = new List<ShelfDetail>();
        }

        public void Update(string shelfCode, int maxLayerCount, string shelfRemark = null)
        {
            SetProperties(shelfCode, maxLayerCount, shelfRemark);
        }
        public void SetProperties(string shelfCode, int maxLayerCount, string shelfRemark = null)
        {
            ShelfCode = shelfCode;
            MaxLayerCount = maxLayerCount;
            ShelfRemark = shelfRemark;
        }
        /// <summary>
        /// 绑定站台
        /// </summary>
        /// <param name="cellId"></param>
        public void SetCell(int cellId,string cellCode)
        {
            CellId = cellId;
            Position = cellCode;
        }

        public void SetAsEnable()
        {
            ShelfStatus = ShelfStatus.Enable;
        }
        public void SetAsDisable()
        {
            ShelfStatus = ShelfStatus.Disable;
        }
        public void SetAsMoving()
        {
            ShelfStatus = ShelfStatus.Moving;
        }
        public void SetAsSelected()
        {
            ShelfStatus = ShelfStatus.Selected;
        }

        public void SetTestDate(DateTime testDate)
        {
            if(MinTestDate==null|| MinTestDate > testDate)
                MinTestDate= testDate;
            if (MaxTestDate == null || MaxTestDate > testDate)
                MaxTestDate= testDate;
        }

        public void UpdateTestDate()
        {
            MinTestDate = null;
            MaxTestDate = null;
            foreach (ShelfDetail shelfDetail in Details)
            {
                if (shelfDetail.TestDate != null)
                {
                    if (MinTestDate == null)
                    {
                        MinTestDate = shelfDetail.TestDate.Value;
                    }
                    else if (MinTestDate.Value > shelfDetail.TestDate.Value)
                    {
                        MinTestDate = shelfDetail.TestDate.Value;
                    }
                    else
                    {
                        MinTestDate = MinTestDate;
                    }
                    if (MaxTestDate == null)
                    {
                        MaxTestDate = shelfDetail.TestDate.Value;
                    }
                    else if (MaxTestDate.Value < shelfDetail.TestDate.Value)
                    {
                        MaxTestDate = shelfDetail.TestDate.Value;
                    }
                    else
                    {
                        MaxTestDate = MaxTestDate;
                    }

                }                
            }
        }
        /// <summary>
        /// 料架编码
        /// </summary>
        [Required]
        public string ShelfCode { get; set; }
        /// <summary>
        /// 料架最大层数
        /// </summary>
        public int MaxLayerCount { get; set; }
        /// <summary>
        /// 工站ID
        /// </summary>
        public int CellId { get; protected set; }
        /// <summary>
        /// 所在位置
        /// </summary>
        public string Position { get; set; }
        /// <summary>
        /// 托盘满空标识
        /// 0，空，1满
        /// </summary>
        //public string FullFlag { get; set; }
        public ShelfStatus ShelfStatus { get;protected set; }
        /// <summary>
        /// 检验科室
        /// </summary>
        public InstrumentType? InstrumentType { get; set; }

        public AreaType AreaType { get; set; }
        /// <summary>
        /// 最小检测时间
        /// </summary>
        public DateTime? MinTestDate { get; set; }
        /// <summary>
        /// 最大检测时间
        /// </summary>

        public DateTime? MaxTestDate { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string ShelfRemark { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
        /// <summary>
        /// 料箱存储明细
        /// </summary>
        public List<ShelfDetail> Details { get; private set; }

        public void AddDetail(int stotageBoxId, string storageBoxBarcode, int layerNo)
        {
            //if (Details.Any(e => e.ShelfId == storageBoxDetailId))
            //{
            //    //throw new DataDictionaryDomainException(message: "数据字典项已存在");
            //}

            Details.Add(new ShelfDetail(Id, stotageBoxId, storageBoxBarcode, layerNo));
        }

        public void RemoveDetail(int shelfDetailId)
        {
            var detail = Details.FirstOrDefault(item => item.Id == shelfDetailId);
            if (null == detail)
            {
                //throw new DataDictionaryDomainException(message: "数据字典项不存在");
            }
            Details.Remove(detail);
        }

    }
}
