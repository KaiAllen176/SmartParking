using Microsoft.EntityFrameworkCore;
using SmartParking.Entities;
using SmartParking.IService;
using SmartParking.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartParking.Service
{
    public class UserService : BaseService, IUserService
    {
        public UserService(DbContext context) : base(context)
        {
            
        }


        public SysUser Login(string username, string password)
        {
            var users = this.Query<SysUser>(u => u.Name == username && u.Password == password).ToList();
            return users.FirstOrDefault();
        }

    }
}
///  Context 就是数据库操作的EFcore的上下文Context，Context的子类AppDbContext中有配置和集合属性