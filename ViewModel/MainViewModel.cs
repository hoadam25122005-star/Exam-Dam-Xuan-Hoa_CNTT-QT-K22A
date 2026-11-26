

using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MauiApp2.ViewModel
{
   public partial class MainViewModel : ObservableObject
    {
        public MainViewModel()
        {
            items = new ObservableCollection<string>();
        }
        [ObservableProperty]
        ObservableCollection<string> items;

        [ObservableProperty]
        string text = string.Empty;
      
        [RelayCommand]
        void Add()
        { if(string.IsNullOrWhiteSpace(text))
            {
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
