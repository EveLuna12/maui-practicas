using MauiApp.ViewModels;

namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage () => InitializeComponent();
		

	void OnOrdenarClicked(object sender, EventArgs e)
	{
		string tamano = "Mediana";
		int total=120;

		if (rdbChica.IsChecked)
		{
			tamano = "Chica";
			total = 80;
		}
		else if (rdbMediana.IsChecked)
		{
			tamano = "Mediana";
			total = 150;
		}
		else if (rdbGrande.IsChecked)
		{
			tamano = "Grande";
			total = 200;
		}

		var extras = new List<string>();
		if (chkJamon.IsChecked)
			extras.Add("Jamón");
		if (chkPepperoni.IsChecked)
			extras.Add("Pepperoni");
		if (chkChampinones.IsChecked)
			extras.Add("Champiñones");

		total += extras.Count * 10;


		if (pckEntrega.SelectedIndex == 1)
		{
			total += 30;
			extras.Add("Entrega a domicilio");
		}
		else
		{
			extras.Add("Para llevar");
		}
		lblResumen.Text = $"Orden: {tamano} con {string.Join(", ", extras)}\nTotal: ${total}";	
	}

}
