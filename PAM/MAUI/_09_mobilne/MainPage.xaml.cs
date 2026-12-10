using _09_mobilne.ViewModel;
using System.Diagnostics;

namespace _09_mobilne
{
    public partial class MainPage : ContentPage
    {
        private Quiz qVm = new Quiz();
        public MainPage()
        {
            InitializeComponent();

            BindingContext = qVm;
        }

        private void nextBtn_Clicked(object sender, EventArgs e)
        {
            qVm.NextQuestion();
        }
    }
}
