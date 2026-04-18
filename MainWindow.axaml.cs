using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using System;


namespace Learning_Skia
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer;
        private double _simulatedRPM = 0;
        private bool _revvingUp = true;
        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += (s, e) => StartSimulation();
        }

        private void StartSimulation()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(50); // 20 FPS обновления
            _timer.Tick += (s, e) =>
            {
                // Эмуляция работы двигателя
                if (_revvingUp)
                {
                    _simulatedRPM += 150; // Газуем
                    if (_simulatedRPM >= 5500) _revvingUp = false;
                }
                else
                {
                    _simulatedRPM -= 200; // Тормозим
                    if (_simulatedRPM <= 0) _revvingUp = true;
                }
                // Находим контрол и передаем значение
                // Если в XAML дал имя <local:TachometerControl x:Name="MyTacho" ... />
                // то пишем: MyTacho.CurrentRPM = _simulatedRPM;

                // Если не давал имя, можно найти так (костыль, но для теста пойдет):
                var tacho = this.FindControl<TachometerControl>("MyTacho");
                if (tacho != null)
                    tacho.CurrentRPM = _simulatedRPM;
            };
            _timer.Start();
        }
    }
}