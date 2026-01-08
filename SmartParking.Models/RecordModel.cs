using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartParking.Models
{
    /// <summary>
    /// 最新通行记录项模型
    /// </summary>
    public class RecordModel
    {
        public string CarImage { get; set; }
        public string Number { get; set; }
        public string RecordInfo { get; set; }
    }
}
