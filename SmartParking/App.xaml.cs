using Microsoft.EntityFrameworkCore;
using Prism.Ioc;
using Prism.Regions;
using Prism.Services.Dialogs;
using Prism.Unity;
using SmartParking.Base;
using SmartParking.IService;
using SmartParking.ORM;
using SmartParking.Service;
using SmartParking.Views;
using System.Configuration;
using System.Data;
using System.Windows;

namespace SmartParking
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<MainView>();
        }

        protected override void InitializeShell(Window shell)
        {
            base.InitializeShell(shell);

            Container.Resolve<IRegionManager>().RegisterViewWithRegion("MainRegion", "DashboardView");
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterDialog<LoginView>();  //  注册成“对话框”
            containerRegistry.RegisterDialogWindow<DialogWindowEx>();   //  注册成“对话框宿主”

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
