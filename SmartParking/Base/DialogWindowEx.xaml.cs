using Prism.Services.Dialogs;
using System.Windows;

namespace SmartParking.Base
{
    /// <summary>
    /// DialogWindowEx.xaml 的交互逻辑。  对话框外壳窗口
    /// </summary>
    public partial class DialogWindowEx : Window, IDialogWindow
    {
        public DialogWindowEx()
        {
            InitializeComponent();

            //this.Loaded += DialogWindowEx_Loaded;
            //this.ContentRendered += DialogWindowEx_ContentRendered;            
        }

        private void DialogWindowEx_Loaded(object sender, RoutedEventArgs e)
        {
            this.SizeToContent = SizeToContent.WidthAndHeight;
        }

        private void DialogWindowEx_ContentRendered(object? sender, EventArgs e)
        {
            this.SizeToContent = SizeToContent.WidthAndHeight;
        }

        public IDialogResult Result { get; set; }
    }
}
