using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using ProtocolAnalyzer.Wpf.ViewModels;
using System.Diagnostics;



namespace ProtocolAnalyzer.Wpf
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer;
        private Polyline _activeCallsLine;
        private List<int> _samples;
        private int _tick;

        public MainWindow()
        {
            InitializeComponent();

            _samples = new List<int>();
            _tick = 0;

            _activeCallsLine = new Polyline
            {
                Stroke = Brushes.Red,
                StrokeThickness = 2
            };

            ActiveCallsCanvas.Children.Add(_activeCallsLine);

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += OnTimerTick;
        }

        // START BUTTON
        private void Start_Click(object sender, RoutedEventArgs e)
        {
            if (!_timer.IsEnabled)
            {
                _samples.Clear();
                _activeCallsLine.Points.Clear();
                _tick = 0;
                _timer.Start();
            }
        }

        // STOP BUTTON
        private void Stop_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
        }

        // TIMER TICK (CAPTURE + GRAPH)
        private void OnTimerTick(object sender, EventArgs e)
        {
            // Simulated active calls
            int activeCalls = 20 + (int)(5 * Math.Sin(_tick / 2.0));
            _samples.Add(activeCalls);

            DrawGraph();
            _tick++;
        }

        private void DrawGraph()
        {
            double width = ActiveCallsCanvas.ActualWidth;
            double height = ActiveCallsCanvas.ActualHeight;

            if (width <= 0 || height <= 0)
                return;

            _activeCallsLine.Points.Clear();

            int maxPoints = 30;
            int startIndex = Math.Max(0, _samples.Count - maxPoints);
            double xStep = width / (maxPoints - 1);

            for (int i = startIndex; i < _samples.Count; i++)
            {
                double x = (i - startIndex) * xStep;
                double y = height - (_samples[i] / 30.0 * height);
                _activeCallsLine.Points.Add(new Point(x, y));
            }
        }

        // FILTER HANDLER (UNCHANGED)
        private void Filter_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            var vm = DataContext as CallSummaryViewModel;
            if (vm == null) return;

            var selected =
                (e.AddedItems[0] as System.Windows.Controls.ComboBoxItem)
                .Content.ToString();

            vm.ApplyFilter(selected);
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ClearCalls_Click(object sender, RoutedEventArgs e)
        {
            var vm = DataContext as CallSummaryViewModel;
            if (vm != null)
            {
                vm.AllCallRecords.Clear();
            }
        }

        private void ResetGraph_Click(object sender, RoutedEventArgs e)
        {
            _samples.Clear();
            _activeCallsLine.Points.Clear();
        }

        private void OpenRepo_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://github.com/",
                UseShellExecute = true
            });
        }

        private void ProjectInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Protocol Analyzer Simulator\nWPF + C#\nBuilt for learning protocol analysis UI",
                "Project Info",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void Rebuild_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Rebuild simulated analyzer data.", "Build");
        }

        private void SimulateError_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Simulated protocol error injected.", "Debug");
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "PDA Packet Data Analyzer\nVersion 1.0",
                "About",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

    }
}
