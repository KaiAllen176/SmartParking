using SmartParking.Entities;
using SmartParking.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartParking.IService
{
    public interface IUserService
    {
        public SysUser Login(string username, string password);
    }
}
