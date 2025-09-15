using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ConversorMoedasMvvmMaui.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private decimal _amount;
        private string _fromCurrency;
        private string _toCurrency;
        private string _result;

        public event PropertyChangedEventHandler PropertyChanged;

        private readonly Dictionary<string, decimal> _toBRL = new()
        {
            { "BRL", 1.00m },
            { "USD", 5.60m },
            { "EUR", 6.10m }
           
        };

        public MainViewModel()
        {
            Currencies = new List<string>(_toBRL.Keys);
            FromCurrency = "USD";
            ToCurrency = "BRL";
            Info = "Conversor de Moedas - MVVM";
            
            ConvertCommand = new Command(OnConvert);
            InverterCommand = new Command(OnInverter);
        }

        public string Info { get; }

        public List<string> Currencies { get; }

        public decimal Amount
        {
            get => _amount;
            set { _amount = value; OnPropertyChanged(); }
        }

        public string FromCurrency
        {
            get => _fromCurrency;
            set { _fromCurrency = value; OnPropertyChanged(); }
        }

        public string ToCurrency
        {
            get => _toCurrency;
            set { _toCurrency = value; OnPropertyChanged(); }
        }

        public string Result
        {
            get => _result;
            set { _result = value; OnPropertyChanged(); }
        }

        public ICommand ConvertCommand { get; }
        public ICommand InverterCommand { get; }

        private void OnConvert()
        {
            try
            {
                decimal valorEmBRL = Amount * _toBRL[FromCurrency];
                decimal valorConvertido = valorEmBRL / _toBRL[ToCurrency];

                Result = $"{Amount} {FromCurrency} = {valorConvertido:F2} {ToCurrency}";
            }
            catch (Exception ex)
            {
                Result = "Erro na conversão: " + ex.Message;
            }
        }

        private void OnInverter()
        {
            var temp = FromCurrency;
            FromCurrency = ToCurrency;
            ToCurrency = temp;
        }

        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
