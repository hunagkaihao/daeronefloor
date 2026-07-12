using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseManagement.AgvTasks.Dto
{
    public class Resultfree4free6serialDto
    {
        public List<DataItem> data { get; set; }
        public int totalNum { get; set; }
        public int pageSize { get; set; }
        public int rowCount { get; set; }
        public string message { get; set; }
        public int pageNum { get; set; }

    }

    public class DataItem
    {
        public string serial { get; set; }
        public string cFree6 { get; set; }
        public string cFree4 { get; set; }
    }

    /// <summary>
    /// GET /Storage/Get 返回体（data 为单个对象）
    /// </summary>
    public class StorageGetFree4Free6SerialResponseDto
    {
        public bool success { get; set; }
        public int code { get; set; }
        public string msg { get; set; }
        public DataItem data { get; set; }
    }
}
