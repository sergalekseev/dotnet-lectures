using System.Windows;

namespace WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int count = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object sender, RoutedEventArgs e)
        {
            count++;
            ResetBtn.Visibility = Visibility.Visible;

            if (count == 1)
                CounterBtn.Content = $"Clicked {count} time";
            else
                CounterBtn.Content = $"Clicked {count} times";
        }

        private void OnResetClicked(object sender, RoutedEventArgs e)
        {
            count = 0;
            ResetBtn.Visibility = Visibility.Collapsed;
            CounterBtn.Content = "Click me";
        }
    }
}