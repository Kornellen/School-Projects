using _09_mobilne.ViewModel;
using _09_mobilne.Pages;
using System.Diagnostics;

namespace _09_mobilne
{
    public partial class MainPage : ContentPage
    {
        private Quiz qVm = new Quiz();
        public MainPage()
        {
            InitializeComponent();
            NavigationPage.SetHasNavigationBar(this, false);
            
            BindingContext = qVm;
        }

        private async void nextBtn_Clicked(object sender, EventArgs e)
        {
            if (qVm.IsEnd()) await Navigation.PushAsync(new SummaryPage(qVm));
         
            qVm.NextQuestion();
        }
    }
}
