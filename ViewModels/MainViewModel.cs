using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
	private string _inputTemperature ="";
	private string _fromUnit = "Celsius (°C)";
	private string _toUnit = "Fahrenheit (°F)";
	private string _result = "0.00 °F";
	private string _formulaDetail = "Ingresa un valor y presiona convertir";

	public MainViewModel()
	{
		Units =
		["Celsius (°C)",
		"Fahrenheit (°F)",
		"Kelvin (K)"
		];

		ConvertCommand = new Command(OnConvert);
		ClearCommand = new Command(OnClear);
		SwapUnitsCommand = new Command(OnSwapUnits);


	}
	public List<string> Units {get; }

	public string InputTemperature
	{
		get => _inputTemperature;
		set
		{
			if(_inputTemperature != value)
			{
				_inputTemperature = value;
				OnPropertyChanged();
			}
		}
	}
	public string FromUnit
	{
		get => _fromUnit;
		set
		{
			if(_fromUnit != value)
			{
				_fromUnit = value;
				OnPropertyChanged();
			}
		}
	}

	public string ToUnit
	{
		get => _toUnit;
		set
		{
			if(_toUnit != value)
			{
				_toUnit = value;
				OnPropertyChanged();
			}
		}
	}

	public string Result
	{
		get => _result;
		private set
		{
			if(_result != value)
			{
				_result = value;
				OnPropertyChanged();
			}
		}
	}

	public string FormulaDetail
	{
		get => _formulaDetail;
		private set
		{
			if(_formulaDetail != value)
			{
				_formulaDetail = value;
				OnPropertyChanged();
			}
		}
	}

	public ICommand ConvertCommand {get; }
	public ICommand ClearCommand {get; }
	public ICommand SwapUnitsCommand {get; }

	private void OnConvert()
	{
		var normalized = InputTemperature.Trim().Replace(',','.');

		if(!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			Result = "Error";
			FormulaDetail = "Ingresa un número válido";
			return;
		}
		double celsius = FromUnit switch
		{
			"Celsius (°C)" => value,
			"Fahrenheit (°F)" => (value - 32.0) * 5.0 / 9,
			"Kelvin (K)" => value - 273.15,
			_ => value
		};

		if(celsius < -273.15)
		{
			Result = "Error";
			FormulaDetail = "No puede ser menor al cero absoluto (-273.15 °C)";
			return;
		}

		double converted = ToUnit switch
		{
			"Celsius (°C)" => celsius,
			"Fahrenheit (°F)" => (celsius * 9.0/ 5.0) + 32.0,
			"Kelvin (K)" => celsius + 273.15,
			_ => celsius
		};

		string symbol = ToUnit switch
		{
            "Celsius (°C)" => "°C",
            "Fahrenheit (°F)" => "°F",
            "Kelvin (K)" => "K",
            _ => ""
        };

		string fromSymbol = FromUnit switch
		{
            "Celsius (°C)" => "°C",
            "Fahrenheit (°F)" => "°F",
            "Kelvin (K)" => "K",
            _ => ""
        };

		Result = $"{converted.ToString("0.##",CultureInfo.InvariantCulture)} {symbol}";
		FormulaDetail = $"{value.ToString("0.##",CultureInfo.InvariantCulture)} {fromSymbol} equivale a";

	}
	private void OnSwapUnits()
	{
		(FromUnit, ToUnit) = (ToUnit, FromUnit);
		if(!string.IsNullOrWhiteSpace(InputTemperature))
		   OnConvert();

	
	}
	private void OnClear()
	{
		InputTemperature = "";
		Result = "0.00";
		FormulaDetail = "Ingresa un valor y presiona convertir";

	}
	public event PropertyChangedEventHandler? PropertyChanged;

	private void OnPropertyChanged([CallerMemberName] string? name = null)
	=> PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));


}
