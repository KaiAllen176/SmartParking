using Prism.Commands;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Services.Dialogs;
using SmartParking.Entities;
using SmartParking.IService;
using SmartParking.Models;
using System.Collections.ObjectModel;

namespace SmartParking.ViewModels
{
    public class MainViewModel : BindableBase
    {
        IRegionManager _regionManager;

        public MainViewModel(IDialogService dialogService, IRegionManager regionManager,IMenuService menuService)
        {
            _regionManager = regionManager;

            //  打开登录窗口
            dialogService.ShowDialog("LoginView",
                result =>
                {
                    if (result.Result != ButtonResult.OK)
                    {
                        Environment.Exit(0);
                    }
                });

            //  当前窗口要做的事    
            OpenViewCommand = new DelegateCommand<MenuItemModel>(DoOpenView);

            //  加载菜单
            originMenus = menuService.GetMenuList().ToList();
            FillMenus(Menus, 0);
        }


        #region 菜单相关
        List<SysMenu> originMenus;

        private ObservableCollection<MenuItemModel> _menus = new ObservableCollection<MenuItemModel>();

        public ObservableCollection<MenuItemModel> Menus
        {
            get { return _menus; }
            set { SetProperty<ObservableCollection<MenuItemModel>>(ref _menus, value); }
        }
        public DelegateCommand<MenuItemModel> OpenViewCommand { get; set; }

        /// <summary>
        /// 往某个菜单集合里加父id为某个值的菜单项
        /// </summary>
        private void FillMenus(ObservableCollection<MenuItemModel> menus, int parent_id)
        {
            var sub = originMenus.Where(m => m.ParentId == parent_id)
                .OrderBy(o => o.Index)
                .ToList();

            if (sub.Count() > 0)
            {
                foreach (Entities.SysMenu item in sub)
                {
                    MenuItemModel model = new MenuItemModel
                    {
                        MenuHeader = item.MenuHeader,
                        MenuIcon = item.MenuIcon,
                        TargetView = item.TargetView
                    };
                    menus.Add(model);

                    FillMenus(model.Children, item.MenuId);
                }
            }
        }

        /// <summary>
        /// 展开子菜单或打开对应的View
        /// </summary>
        /// <param name="model"></param>
        private void DoOpenView(MenuItemModel model)
        {
            //  RegionManager 请求导航到指定的 View
            // 需要判断：双击的是父节点的时候，关闭或者打开子菜单；双击的是子节点，打开对应的页面
            if (model.Children != null && model.Children.Count > 0)
            {
                model.IsExpanded = !model.IsExpanded;
            }
            else if (!string.IsNullOrEmpty(model.TargetView))
            {
                _regionManager.RequestNavigate("MainRegion", model.TargetView);
            }
        }
        #endregion
    }
}
