using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SmartParking.Models
{
    /// <summary>
    /// 通行记录项模型
    /// </summary>
    public class PassRecordItemModel
    {
        public ICommand RecordItemCommand { get; set; } = new DelegateCommand(() =>
        {

        });
        public ICommand MenuItemCommand { get; set; }
        public string PassDate { get; set; }

        public string Passageway { get; set; }

        public string TollCollector { get; set; }

        public string LiftingState { get; set; }
        public double Discount { get; set; }
        public string State { get; set; }
    }
}
