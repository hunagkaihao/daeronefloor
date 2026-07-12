namespace Lion.AbpPro.ConfigurationOptions
{
    public class AGVOptions
    {
        /// <summary>
        /// AGV��������ַ
        /// </summary>
        public string Server { get; set; }
        /// <summary>
        /// �Ƿ����
        /// </summary>
        public string Enable { get; set; }
        /// <summary>
        /// ������������
        /// </summary>
        public string LiftTaskType { get; set; }
        /// <summary>
        /// ������������
        /// </summary>
        public string LiftEmptyTaskType { get; set; }
        /// <summary>
        /// ƽ����������
        /// </summary>
        public string FloorTaskType { get; set; }
        /// <summary>
        /// ƽ��ճ���������
        /// </summary>
        public string FloorEmptyTaskType { get; set; }
        /// <summary>
        /// CTU�����������
        /// </summary>
        public string CTUInTaskType { get; set; }
        /// <summary>
        /// CTU������������
        /// </summary>
        public string CTUOutTaskType { get; set; }

        /// <summary>
        /// CTU���⵽��ת��������
        /// </summary>
        public string CTUOutDZTaskType { get; set; }

        /// <summary>
        /// CTU�����������
        /// </summary>
        public string SSXCTUInTaskType { get; set; }
        /// <summary>
        /// CTU������������
        /// </summary>
        public string SSXCTUOutTaskType { get; set; }

        /// <summary>
        /// CTU移库任务类型
        /// </summary>
        public string CTUTransferTaskType { get; set; }

        /// <summary>
        /// 缓存线空箱入仓库任务类型
        /// </summary>
        public string F017TaskType { get; set; }

        /// <summary>
        /// 热出库翻斗空箱入缓存线任务类型
        /// </summary>
        public string F015TaskType { get; set; }

        /// <summary>
        /// F016任务类型（物料直接出库）
        /// </summary>
        public string F016TaskType { get; set; }

        /// <summary>
        /// F021任务类型（地面缓存区出库）
        /// </summary>
        public string F021TaskType { get; set; }

        /// <summary>
        /// RKM001任务类型（物料出库且空满交换）
        /// </summary>
        public string RKMTaskType { get; set; }

        /// <summary>
        /// HCKM001任务类型（缓存备料快空满交换）
        /// </summary>
        public string HCKMTaskType { get; set; }

        /// <summary>
        /// 地面-热翻斗备料任务类型（默认RCS模板 F0004）
        /// </summary>
        public string GroundHotFlipperPrepareTaskType { get; set; }
    }
}