using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SmartParking.Entities;
using System.Globalization;

namespace SmartParking.ORM
{
    /// <summary>
    /// EF Core 的全局配置
    /// </summary>
    public class AppDbContext : DbContext
    {
        // 1. DI 入口：框架把配置好的 DbContextOptions 塞进来
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {   }

        // 2. 兜底连接串：只有在代码里手动 new AppDbContext() 时才会走到这里。配置数据库连接字符串
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=SmartParking;Integrated Security=True;Trust Server Certificate=True");
            }
        }

        // 3. 实体↔表 映射规则
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 把菜单图标字段做自定义转换：字符 ↔ 16 进制字符串
            //  字体图标编号的转换。Unicode 字符（用于界面显示）和其十六进制编码（用于数据库存储，无'&#....;(\u....) 这个XAML（C#）里Unicode编码的前后缀'）之间的转换
            //  页面 =》数据库的转换
            //  数据库 =》页面的转换
            ValueConverter iconValueConverter =
                new ValueConverter<string, string>(
                    p2d => string.IsNullOrEmpty(p2d) ? null : ((int)p2d.ToArray()[0]).ToString("x"),
                    d2p => d2p == null ? "" : ((char)int.Parse(d2p, NumberStyles.HexNumber)).ToString()
                    );
            modelBuilder.Entity<SysMenu>()
                .Property(m => m.MenuIcon)
                .HasConversion(iconValueConverter);
        }

        // 4. 声明“数据门户”——每个 DbSet 对应一张表
        public virtual DbSet<SysUser> SysUser { get; set; }
        public virtual DbSet<SysMenu> SysMenu { get; set; }
    }
}
 