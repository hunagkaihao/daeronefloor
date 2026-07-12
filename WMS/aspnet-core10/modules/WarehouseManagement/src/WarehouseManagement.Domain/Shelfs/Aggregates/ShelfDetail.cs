using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace WarehouseManagement.Shelfs.Aggregates
{
    public class ShelfDetail : AuditedEntity<int>
    {
        /// <summary>
        /// 料架ID
        /// </summary>
        public int ShelfId { get; set; }
        /// <summary>
        /// 料箱ID
        /// </summary>
        public int StotageBoxId { get; set; }
        /// <summary>
        /// 料箱条码
        /// </summary>
        public string StorageBoxBarcode { get; set; }
        /// <summary>
        /// 料箱所在层
        /// </summary>
        public int LayerNo { get; set; }
        /// <summary>
        /// 检验时间
        /// </summary>
        public DateTime? TestDate { get; set; }

        private ShelfDetail()
        {
        }
        public ShelfDetail(int shelfId, int stotageBoxId, string storageBoxBarcode, int layerNo)
        {
            //Id = id;
            SetProperties(shelfId, stotageBoxId, storageBoxBarcode, layerNo);
        }


        public void SetProperties(int shelfId, int stotageBoxId, string storageBoxBarcode, int layerNo)
        {
            ShelfId = shelfId;
            StotageBoxId = stotageBoxId;
            StorageBoxBarcode = storageBoxBarcode;
            LayerNo = layerNo;
        }

        public void UpdateDetail(int shelfId, int stotageBoxId, string storageBoxBarcode, int layerNo)
        {
            SetProperties(shelfId, stotageBoxId, storageBoxBarcode, layerNo);
        }
    }
}
