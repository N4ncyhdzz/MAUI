using Android.App.Admin;

namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage()=> InitializeComponent();
	
	void OnOrdenar(object sender, EventArgs e)
	{
		string nombre= string.IsNullOrWhiteSpace(txtNombre.Text) ? "Cliente" : txtNombre.Text;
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
		if(chkPina.IsChecked) extras.Add("Piña");
		if(chkAceitunas.IsChecked) extras.Add("Aceitunas");
		if(chkTocino.IsChecked) extras.Add("Tocino");


		total+=extras.Count*10;
		if(pckEntrega.SelectedIndex == 1) total+=30;
		lblResumen.Text = $"Cliente: {nombre}\nOrden: Pizza {tamano} con {string.Join(",", extras)}.\nTotal: ${total}";

	}

		void OnReset(object sender, EventArgs e)
		{
			txtNombre.Text = string.Empty;
			rdbChica.IsChecked = false;
			rdbMediana.IsChecked = false;
			rdbGrande.IsChecked = false;
			chkJamon.IsChecked = false;
			chkPepperoni.IsChecked = false;
			chkChampinones.IsChecked = false;
			chkPina.IsChecked = false;
			chkAceitunas.IsChecked = false;
			chkTocino.IsChecked = false;
			pckEntrega.SelectedIndex = -1;
			lblResumen.Text = string.Empty;
		}
	}


