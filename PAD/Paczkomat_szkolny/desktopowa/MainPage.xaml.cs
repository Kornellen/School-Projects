using System.Collections.ObjectModel;
using konsola;
namespace desktopowa;

public partial class MainPage : ContentPage
{
	public ObservableCollection<Paczka> Paczki {get; set;} = new();
	private float TotalCost {get; set;}
	public MainPage()
	{
		InitializeComponent();

		BindingContext = this;
	}

    private void clearBtn_Clicked(object sender, EventArgs e)
	{
		Paczki.Clear();
		
		TotalCost = 0;
		masaEntr.Text = string.Empty;
		bokEntr.Text = string.Empty;
		totalCostLbl.Text = $"Łącznie: {TotalCost} zł";
	}

    private void addBtn_Clicked(object sender, EventArgs e)
    {
		try
		{
			int masa = Convert.ToInt32(masaEntr.Text);
			int bok = Convert.ToInt32(bokEntr.Text);
			
			Paczka paczka = new Paczka(masa, bok);

			
			TotalCost += (float)paczka.Koszt() / 100;
			Paczki.Add(paczka);

			totalCostLbl.Text = $"Łącznie: {TotalCost} zł";
		}
		catch (System.Exception)
		{			
		}
    }

}
