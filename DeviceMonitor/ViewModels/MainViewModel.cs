using DeviceMonitor.Base;
using DeviceMonitor.Models;
using DeviceMonitor.Services;
using LiveCharts;
using LiveCharts.Wpf;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Windows;

namespace DeviceMonitor.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly TcpService _tcpService = new TcpService();
        private CancellationTokenSource _cts;
        private bool _isConnected;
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
            StartCommand = new RelayCommand(async () => await StartAsync());
            StopCommand = new RelayCommand(async () => await StopAsync());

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
            try
            {
                if (!_isConnected)
                {
                    await _tcpService.ConnectAsync("172.21.84.131", 8080);
                    _isConnected = true;
                }

                await _tcpService.SendCommandAsync("START");

                _cts = new CancellationTokenSource();

                await ReceiveAsync(_cts.Token);

            }
            catch (Exception ex)
            {

                MessageBox.Show("Connection Failed.");
            }
        }

        private async Task ReceiveAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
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
            catch (Exception ex)
            {
                MessageBox.Show("Connection Lost.");
                _isConnected = false;
            }
        }

        private void AddDataPoint(SensorData data)
        {
            Temperatures.Add(data.Temperature);

            if (Temperatures.Count > 31)
                Temperatures.RemoveAt(0);
        }

        public async Task StopAsync()
        {
            try
            {
                _cts.Cancel();
                await _tcpService.SendCommandAsync("STOP");
            }
            catch (Exception)
            {

                MessageBox.Show("Stop Command Error.");
            }
        }
    }
}
