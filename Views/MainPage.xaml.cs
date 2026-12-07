using MauiApp.ViewModels;

namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage() => InitializeComponent();
	
	void OnSaludar(object sender, EventArgs e)
	{
		if(string.IsNullOrWhiteSpace(txtNombre.Text))
		{
			lblResultado.Text = "Escriba su nombre";

		} else
		{
			lblResultado.Text = $"Hola {txtNombre.Text.Trim()}";
		}

	}
	
}
