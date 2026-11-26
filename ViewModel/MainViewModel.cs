

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MauiApp2.ViewModel
{
   public partial class MainViewModel : ObservableObject
    {
        IConnectivity connectivity;
        public MainViewModel(IConnectivity connectivity)
        {
            items = new ObservableCollection<string>();
            this.connectivity = connectivity;
        }
        [ObservableProperty]
        ObservableCollection<string> items;

        [ObservableProperty]
        string text = string.Empty;
      
        [RelayCommand]
        async Task Add()
        { if(string.IsNullOrWhiteSpace(text))
            {
                return;
            }
            if(connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                await Shell.Current.DisplayAlert("No Internet", "Please check your internet connection", "OK");
                return;
            }
            items.Add(text);  
            text = string.Empty;
        }
        [RelayCommand]
        void Remove(string item)
        {
            if (items.Contains(item))
            {
                items.Remove(item);
            }
            }
        [RelayCommand]
        async Task Tap(string s)
        {
            await Shell.Current.GoToAsync($"{nameof(DetailPage)}?Text={s}");
            
        }
    }

}
