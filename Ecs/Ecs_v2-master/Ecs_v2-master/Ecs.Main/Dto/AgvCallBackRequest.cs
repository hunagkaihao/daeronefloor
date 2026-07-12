namespace Ecs.Main.Dto
{
    /// <summary>
    /// AGV回调请求
    /// </summary>
    public class AgvCallBackRequest
    {
        /// <summary>
        /// 区域编码（可空）
        /// </summary>
        public string? AreaCode { get; set; }

        /// <summary>
        /// 工位/泊位编码（可空）
        /// </summary>
        public string? BerthCode { get; set; }

        /// <summary>
        /// 任务请求编号，唯一
        /// </summary>
        public string? ReqCode { get; set; }
        
        /// <summary>
        /// 请求时间截 格式: "yyyy-MM-dd HH:mm:ss"
        /// </summary>
        public string? ReqTime { get; set; }
        
        /// <summary>
        /// TCP 协议必传，REST 协议不用传
        /// </summary>
        public string? InterfaceName { get; set; }
        
        /// <summary>
        /// 地码 X 坐标(mm)
        /// </summary>
        public double CooX { get; set; }
        
        /// <summary>
        /// 地码 Y 坐标(mm)
        /// </summary>
        public double CooY { get; set; }
        
        /// <summary>
        /// 当前位置编号
        /// </summary>
        public string? CurrentPositionCode { get; set; }
        
        /// <summary>
        /// 自定义字段，不超过 2000 个字符
        /// </summary>
        public object Data { get; set; }
        
        /// <summary>
        /// 地图编号
        /// </summary>
        public string? MapCode { get; set; }
        
        /// <summary>
        /// 地码编号，唯一标识
        /// </summary>
        public string? MapDataCode { get; set; }
        
        /// <summary>
        /// 方法名, 可使用任务类型做为方法名
        /// </summary>
        public string? Method { get; set; }
        
        /// <summary>
        /// 货架编号
        /// </summary>
        public string? PodCode { get; set; }
        
        /// <summary>
        /// "180","0","90","-90" 分别对应地图的"左","右","上","下"
        /// </summary>
        public string? PodDir { get; set; }
        
        /// <summary>
        /// AGV 编号（同 agvCode）
        /// </summary>
        public string? RobotCode { get; set; }
        
        /// <summary>
        /// 当前任务单号
        /// </summary>
        public string? TaskCode { get; set; }
        
        /// <summary>
        /// 工作位，与 RCS-2000 端配置的位置名称一致
        /// </summary>
        public string? WbCode { get; set; }
        
        /// <summary>
        /// 呼叫点
        /// </summary>
        public string? CallCode { get; set; }

        /// <summary>
        /// 呼叫类型（可空）
        /// </summary>
        public string? CallTyp { get; set; }

        /// <summary>
        /// 客户编码（可空）
        /// </summary>
        public string? ClientCode { get; set; }
        
        /// <summary>
        /// 料箱编码
        /// </summary>
        public string? CtnrCode { get; set; }

        /// <summary>
        /// 容器类型（可空）
        /// </summary>
        public string? CtnrTyp { get; set; }

        /// <summary>
        /// 当前呼叫点（可空）
        /// </summary>
        public string? CurrentCallCode { get; set; }
        
        /// <summary>
        /// 当前仓位
        /// </summary>
        public string? StgBinCode { get; set; }

        /// <summary>
        /// 绑定标识：1=绑定，0=解绑（可空）
        /// </summary>
        public string? IndBind { get; set; }

        /// <summary>
        /// 地图短名（可空）
        /// </summary>
        public string? MapShortName { get; set; }

        /// <summary>
        /// 物料批次（可空）
        /// </summary>
        public string? MaterialLot { get; set; }

        /// <summary>
        /// 组织编码（可空）
        /// </summary>
        public string? OrgCode { get; set; }

        /// <summary>
        /// 货架数量（可空）
        /// </summary>
        public string? PodNum { get; set; }

        /// <summary>
        /// 货架类型（可空）
        /// </summary>
        public string? PodTyp { get; set; }

        /// <summary>
        /// 任务类型（可空）
        /// </summary>
        public string? TaskTyp { get; set; }

        /// <summary>
        /// 访问令牌（可空）
        /// </summary>
        public string? TokenCode { get; set; }

        /// <summary>
        /// 用户名（可空）
        /// </summary>
        public string? Username { get; set; }
    }
}

