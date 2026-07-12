using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecs.BgJob
{
    [AttributeUsage(AttributeTargets.Class)]
    public class StationAttribute : Attribute
    {
        private string stationCode;

        public string StationCode
        {
            get { return stationCode; }
            set { stationCode = value; }
        }

        public StationAttribute(string sCode)
        {
            stationCode = sCode;
        }
    }
}
