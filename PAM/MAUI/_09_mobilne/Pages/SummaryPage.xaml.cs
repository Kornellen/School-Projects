using _09_mobilne.ViewModel;

namespace _09_mobilne.Pages;

public partial class SummaryPage : ContentPage
{
	Quiz quiz;
	public SummaryPage(Quiz q)
	{
		quiz = q;
		
		InitializeComponent();
		NavigationPage.SetHasNavigationBar(this, false);

		BindingContext = quiz;
	}

    private async void againBtn_Clicked(object sender, EventArgs e)
    {
		quiz.ClearQuizData();
		
		await Navigation.PopAsync();
    }
}