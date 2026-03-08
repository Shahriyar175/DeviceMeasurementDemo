using DeviceMonitor.Base;
using DeviceMonitor.Models;
using DeviceMonitor.Services;
using LiveCharts;
using LiveCharts.Wpf;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace DeviceMonitor.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly TcpService _tcpService = new TcpService();
        private bool _isRunning = true;
        private float _temperature;
        private float _humidity;
        private float _pressure;

        public ChartValues<double> Temperatures { get; set; }
        public SeriesCollection Series { get; set; }

        public float Temperature
        {
            get { return _temperature; }
            set { _temperature = value;  OnPropertyChanged(); }
        }
        public float Humidity
        {
            get { return _humidity; }
            set { _humidity = value; OnPropertyChanged(); }
        }
        public float Pressure
        {
            get { return _pressure; }
            set { _pressure = value; OnPropertyChanged(); }
        }

        public RelayCommand StartCommand { get; }
        public RelayCommand StopCommand { get; }

        public MainViewModel()
        {
            StartCommand = new RelayCommand(async () => await _tcpService.SendCommandAsync("START"));
            StopCommand = new RelayCommand(async () => await _tcpService.SendCommandAsync("STOP"));

            Temperatures = new ChartValues<double>();

            Series = new SeriesCollection
            {
                new LineSeries
                {
                    Values = Temperatures,

                }
            };
        }

        public async Task StartAsync()
        {
            await _tcpService.ConnectAsync("172.21.84.131", 8080);

            while (_isRunning)
            {
                SensorData data = await _tcpService.ReceiveDataAsync();

                App.Current.Dispatcher.Invoke(() =>
                {
                    Temperature = data.Temperature;
                    Humidity = data.Humidity;
                    Pressure = data.Pressure;

                    AddDataPoint(data);
                });
            }
        }

        private void AddDataPoint(SensorData data)
        {
            Temperatures.Add(data.Temperature);

            if (Temperatures.Count > 30)
                Temperatures.RemoveAt(0);
        }
    }
}
