using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConversorTemperaturasMVVM;
using System.Windows.Input;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace ConversorTemperaturasMVVM.ViewModel
{
        public class MainViewModel : INotifyPropertyChanged
        {
            private string _celsius;
            private string _resultado;

            public string Celsius
            {
                get => _celsius;
                set
                {
                    _celsius = value;
                    OnPropertyChanged();
                }
            }

            public string Resultado
            {
                get => _resultado;
                set
                {
                    _resultado = value;
                    OnPropertyChanged();
                }
            }

            public ICommand ConvertCommand { get; }
            public ICommand ClearCommand { get; }

            public MainViewModel()
            {
                ConvertCommand = new Command(Converter);
                ClearCommand = new Command(Limpar);
            }

            private void Converter()
            {
                if (double.TryParse(Celsius.Replace(",", "."),
                                    System.Globalization.CultureInfo.InvariantCulture,
                                    out double celsius))
                {
                    double fahrenheit = (celsius * 9 / 5) + 32;
                    

                    Resultado = $"Fahrenheit: {fahrenheit:F2} °F";
                }
                else
                {
                    Resultado = "Valor inválido!";
                }
            }

            private void Limpar()
            {
                Celsius = string.Empty;
                Resultado = string.Empty;
            }

            public event PropertyChangedEventHandler PropertyChanged;
            protected void OnPropertyChanged([CallerMemberName] string name = null) =>
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
}
