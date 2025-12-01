using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Models
{
    public class ModbusAdu
    {
        public DateTime RecordTime { get; set; }
        public List<byte> Request { get; set; }
        public List<byte> Response { get; set; }
    }
}
