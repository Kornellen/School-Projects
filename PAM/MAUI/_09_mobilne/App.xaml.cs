using _09_mobilne.Pages;
using _09_mobilne.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace _09_mobilne
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new MainPage());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(MainPage);
        }
    }
}