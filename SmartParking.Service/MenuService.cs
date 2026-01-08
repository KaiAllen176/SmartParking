using Microsoft.EntityFrameworkCore;
using SmartParking.Entities;
using SmartParking.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartParking.Service
{
    public class MenuService : BaseService, IMenuService
    {
        public MenuService(DbContext dbContext) : base(dbContext)
        {
            
        }

        public IEnumerable<SysMenu> GetMenuList()
        {
            return this.Query<SysMenu>(m => 1 == 1);
        }
    }
}
