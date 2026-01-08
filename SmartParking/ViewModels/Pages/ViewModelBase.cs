using Prism.Commands;
using Prism.Regions;

namespace SmartParking.ViewModels.Pages
{
    /// <summary>
    /// 导航页的ViewModel的基类，提供页面标题，关闭命令等通用功能
    /// </summary>
    public class ViewModelBase : INavigationAware
    {
        public string PageTitle { get; set; } = "页面标题";
        private string PageName { get; set; }   //  视图页面名称，导航时设置，用于关闭页面时识别
        public bool IsCanClose { get; set; } = true;
        public DelegateCommand CloseCommand { get; set; }
        IRegionManager _regionManager;

        public ViewModelBase(IRegionManager regionManager)
        {
            _regionManager = regionManager;

            CloseCommand = new DelegateCommand(DoClose);
        }

        /// <summary>
        /// 页面关闭
        /// </summary>
        private void DoClose()
        {
            //  拿到主区域，从区域里移除对应的页面，根据页面的名称
            var region = _regionManager.Regions["MainRegion"];
            var view = region.Views.Where(v => v.GetType().Name == PageName).FirstOrDefault();
            if (view != null)
            {
                region.Remove(view);
            }
        }

        /// <summary>
        /// 导航到该页面时触发
        /// </summary>
        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            PageName = navigationContext.Uri.ToString();
        }

        /// <summary>
        /// 是否能够重用
        /// </summary>
        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        /// <summary>
        /// 离开该页面时触发
        /// </summary>
        public void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }
    }
}
