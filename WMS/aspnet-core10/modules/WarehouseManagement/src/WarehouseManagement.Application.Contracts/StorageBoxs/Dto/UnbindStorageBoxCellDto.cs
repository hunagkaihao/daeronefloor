using System.ComponentModel.DataAnnotations;

namespace WarehouseManagement.StorageBoxs.Dto
{
    /// <summary>
    /// 容器解绑库位-请求DTO
    /// </summary>
    public class UnbindStorageBoxCellDto
    {
        /// <summary>
        /// 容器编号（托盘条码）
        /// </summary>
        [Required(ErrorMessage = "容器编号不能为空")]
        public string StorageBoxBarcode { get; set; }

        /// <summary>
        /// 容器类型（用于RCS接口）
        /// 可选，如果为空则从容器信息中获取
        /// </summary>
        public string CtnrTyp { get; set; }
    }
}
