namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage()=> InitializeComponent();
	
	void OnOrdenar(object sender, EventArgs e)
	{
		string tamano = "Mediana";
		int total=120;

		if(rdbChica.IsChecked)
		{
			tamano="Chica";
			total=80;

		} 
		else if(rdbMediana.IsChecked)
		{
			tamano="Mediana";
			total=150;

		} 
		else
		{
			tamano="Grande";
			total=200;
		}

		var extras = new List<string>();
		if(chkJamon.IsChecked) extras.Add("Jamon");
		if(chkPepperoni.IsChecked) extras.Add("Pepperoni");
		if(chkChampinones.IsChecked) extras.Add("Champiñones");

		total+=extras.Count*10;
		lblResumen.Text=$"Orden: {tamano} con {string.Join(", ",extras)}. Total: ${total}";
	}
}
