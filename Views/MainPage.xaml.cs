using MauiApp.ViewModels;

namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage () => InitializeComponent();
		

	async void OnOrdenarClicked(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(txtNombre.Text))
		{
			await DisplayAlertAsync("Falta el nombre", "Escribe el nombre de la persona antes de ordenar.", "Aceptar");
			return;	
		}

		string tamano = "Mediana";
		int total = 150;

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
		if (chkPina.IsChecked)
			extras.Add("Piña");
		if (chkExtraQueso.IsChecked)
			extras.Add("Extra queso");
		if (chkCebolla.IsChecked)
			extras.Add("Cebolla");

		total += extras.Count * 10;

		string entrega;
		if (pckEntrega.SelectedIndex == 1)
		{
			total += 30;
			entrega = "Entrega a domicilio";
		}
		else
		{
			entrega = "Para llevar";
		}

		lblNombrePedido.Text = txtNombre.Text.Trim();
		lblTipoPizza.Text = tamano;
		lblEntrega.Text = entrega;
		lblTotal.Text = $"${total}";
		MostrarIngredientes(extras);
		bdrResumen.IsVisible = true;
	}

	void MostrarIngredientes(IReadOnlyList<string> ingredientes)
	{
		grdIngredientes.Children.Clear();
		grdIngredientes.RowDefinitions.Clear();

		if (ingredientes.Count == 0)
		{
			grdIngredientes.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
			var sinIngredientes = new Label { Text = "Sin ingredientes extra" };
			grdIngredientes.Add(sinIngredientes, 0, 0);
			Grid.SetColumnSpan(sinIngredientes, 2);
			return;
		}

		for (int fila = 0; fila < (ingredientes.Count + 1) / 2; fila++)
		{
			grdIngredientes.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
			grdIngredientes.Add(new Label { Text = ingredientes[fila * 2] }, 0, fila);

			int indiceColumnaDerecha = fila * 2 + 1;
			if (indiceColumnaDerecha < ingredientes.Count)
				grdIngredientes.Add(new Label { Text = ingredientes[indiceColumnaDerecha] }, 1, fila);
		}
	}

}
