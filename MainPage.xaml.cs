using MauiApp2.ViewModel;

namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {

        public MainPage(MainViewModel Viewmodel)
        {
            InitializeComponent();
            BindingContext = Viewmodel;
        }

       
    }
}
