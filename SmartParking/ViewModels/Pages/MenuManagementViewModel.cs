using Prism.Commands;
using Prism.Regions;
using SmartParking.IService;
using SmartParking.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartParking.ViewModels.Pages
{
    public class MenuManagementViewModel : ViewModelBase
    {
        IMenuService _menuService;
        public MenuManagementViewModel(IRegionManager regionManager, IMenuService menuService) : base(regionManager)
        {
            PageTitle = "菜单数据维护";
            _menuService = menuService;

            Refresh();
        }

        public ObservableCollection<MenuItemModel> Menus { get; set; } =
            new ObservableCollection<MenuItemModel>();
        List<Entities.SysMenu> originMenus;

        private void Refresh()
        {
            originMenus = _menuService.GetMenuList().ToList();
            FillMenus(Menus, 0); 
        }

        /// <summary>
        /// 填充菜单集合。往某个集合里加父id为某个值的项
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
                        TargetView = item.TargetView,
                        ParentId = parent_id,
                        IsExpanded = true
                    };
                    menus.Add(model);

                    FillMenus(model.Children, item.MenuId);
                }

                if (parent_id > 0)
                {
                    menus[menus.Count - 1].IsLastChild = true;
                }
            }
        }

    }
}
