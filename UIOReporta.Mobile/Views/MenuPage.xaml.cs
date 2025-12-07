using CommunityToolkit.Mvvm.Input;

using UIOReporta.Mobile.ViewModels;

namespace UIOReporta.Mobile.Views;

public partial class MenuPage : ContentPage
{
    public MenuPage()
    {
        InitializeComponent();
        BindingContext = new MenuViewModel();
    }
}
