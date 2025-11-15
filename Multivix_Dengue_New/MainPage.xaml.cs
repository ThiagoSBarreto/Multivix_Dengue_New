using Multivix_Dengue_New.ViewModels;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Multivix_Dengue_New
{
    public partial class MainPage : ContentPage, INotifyPropertyChanged
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new MainPageViewModel(this);
        }

        private async void OnImageTapped(object sender, TappedEventArgs e)
        {
            if (sender is Image img && img.BindingContext is Multivix_Dengue_New.Models.ImageModel model)
            {
                var page = new Pages.ImageDetailPage(model);
                await Navigation.PushAsync(page);
            }
        }
    }
}
