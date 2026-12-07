using LapusteaLaviniaLab7.Models;
using LapusteaLaviniaLab7.PageModels;

namespace LapusteaLaviniaLab7.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}