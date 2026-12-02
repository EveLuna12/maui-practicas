using System.ComponentModel;
using System.Windows.Input;

namespace MauiApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    string celsius = "";
    string fahrenheit = "";
    bool desdeCelsius = true;

    public ICommand ConvertirCommand { get; }

    public MainViewModel()
    {
        ConvertirCommand = new Command(Convertir);
    }

    public string Celsius
    {
        get => celsius;
        set { celsius = value; desdeCelsius = true; Avisar("Celsius"); }
    }

    public string Fahrenheit
    {
        get => fahrenheit;
        set { fahrenheit = value; desdeCelsius = false; Avisar("Fahrenheit"); }
    }

    void Convertir()
    {
        if (desdeCelsius)
        {
            if (double.TryParse(celsius, out double c))
            {
                fahrenheit = (c * 9 / 5 + 32).ToString("0.##");
                Avisar("Fahrenheit");
            }
        }
        else
        {
            if (double.TryParse(fahrenheit, out double f))
            {
                celsius = ((f - 32) * 5 / 9).ToString("0.##");
                Avisar("Celsius");
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    void Avisar(string nombre)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
    }
}