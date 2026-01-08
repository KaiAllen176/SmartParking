using Microsoft.EntityFrameworkCore;
using Prism.Ioc;
using Prism.Regions;
using Prism.Unity;
using SmartParking.Base;
using SmartParking.IService;
using SmartParking.ORM;
using SmartParking.Service;
using SmartParking.Views;
using System.Windows;

namespace SmartParking
{
    /// <summary>
    /// 程序入口
    /// </summary>
    public partial class App : PrismApplication
    {
        //  创建应用程序的主窗口
        protected override Window CreateShell()
        {
            return Container.Resolve<MainView>();
        }

        //  初始化主窗口
        protected override void InitializeShell(Window shell)
        {
            base.InitializeShell(shell);

            Container.Resolve<IRegionManager>().RegisterViewWithRegion("MainRegion", "DashboardView");
        }

        //  注册类型
        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterDialog<LoginView>();  //  注册成“对话框内容”
            containerRegistry.RegisterDialogWindow<DialogWindowEx>();   //  注册成“对话框窗口”

            //  注册相关的实体
            containerRegistry.Register<DbContext, AppDbContext>();
            containerRegistry.Register<IUserService, UserService>();
            containerRegistry.Register<IMenuService, MenuService>();

            //  注册导航页面
            containerRegistry.RegisterForNavigation<Views.Pages.DashboardView>();
            containerRegistry.RegisterForNavigation<Views.Pages.MenuManagementView>();
            containerRegistry.RegisterForNavigation<Views.Pages.UserManagementView>();
        }
    }

}
