using SmartParking.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartParking.IService
{
    public interface IMenuService
    {
        IEnumerable<SysMenu> GetMenuList();
    }
}
