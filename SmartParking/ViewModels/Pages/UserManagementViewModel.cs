using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartParking.ViewModels.Pages
{
    public class UserManagementViewModel : ViewModelBase
    {
        public UserManagementViewModel(IRegionManager regionManager) : base(regionManager)
        {
            PageTitle = "系统用户管理";
        }
    }
}
