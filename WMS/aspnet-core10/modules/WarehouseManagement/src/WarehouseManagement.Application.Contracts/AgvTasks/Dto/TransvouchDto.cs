using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace WarehouseManagement.AgvTasks.Dto
{
    public class TransvouchDto
    {
        //转入部门编码
        public string idepcode { get; set; }
        public string idepname { get; set; }
        //转出部门编码
        public string odepcode { get; set; }

        public string odepname { get; set; }
        //入库类别编码
        public string irdcode { get; set; }

        public string irdname { get; set; }
        //出库类别编码
        public string ordcode { get; set; }

        public string ordname { get; set; }
        //转入仓库编码
        public string iwhcode { get; set; }
        //转入仓库步骤名
        public string iwhname { get; set; }
        //转出仓库编码
        public string owhcode { get; set; }
        //转出仓库步骤名
        public string owhname { get; set; }

        //调用时间
        public string date { get; set; }
        public string memory { get; set; }

        public string auditperson { get; set; }

        public string auditdate { get; set; }
        //调用者
        public string maker { get; set; }

        public string csource { get; set; }
        public List<EntryDto> entry { get; set; }

        public TransvouchDto(string idepcode, string odepcode, string irdcode, string ordcode, string iwhcode, string iwhname, string owhcode, string owhname, string tvcode, string date, string maker,List<EntryDto> entry)
        {
            this.idepcode = idepcode;
            this.odepcode = odepcode;
            this.irdcode = irdcode;
            this.ordcode = ordcode;
            this.iwhcode = iwhcode;
            this.iwhname = iwhname;
            this.owhcode = owhcode;
            this.date = date;
            this.maker = maker;
            this.entry = entry;
        }
        public TransvouchDto()
        {
            this.entry = new List<EntryDto>();
        }


    }
}
