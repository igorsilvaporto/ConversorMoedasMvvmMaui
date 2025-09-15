using ConversorMoedasMvvmMaui.ViewModels;

namespace ConversorMoedasMvvmMaui
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();

            BindingContext = new MainViewModel();
        }
    }
}
