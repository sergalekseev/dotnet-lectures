using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow1 : Window
    {
        public MainWindow1()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }

    public class MainViewModel : BaseViewModel
    {
        private int _count;

        public MainViewModel()
        {
            _count = 0;

            IncrementCommand = new AsyncCommand(IncrementClicked);
            ResetCommand = new AsyncCommand(ResetClicked);
        }

        public int Count
        {
            get => _count;
            set
            {
                var isChanged = SetProperty(ref _count, value);

                if (!isChanged) return;

                RaisePropertyChangedEvent(nameof(IncrementButtonText));
                RaisePropertyChangedEvent(nameof(IsResetButtonVisible));
            }
        }

        public string IncrementButtonText => _count switch
        {
            1 => $"Clicked {_count} time",
            > 1 => $"Clicked {_count} times",
            _ => "Click me"
        };

        public bool IsResetButtonVisible => _count > 0;

        public ICommand IncrementCommand { get; }

        public ICommand ResetCommand { get; }

        private Task IncrementClicked()
        {
            Count++;
            return Task.CompletedTask;
        }

        private Task ResetClicked()
        {
            Count = 0;
            return Task.CompletedTask;
        }
    }

    public class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }

        protected void RaisePropertyChangedEvent(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class AsyncCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        private readonly Func<Task> _execute;
        private readonly Func<bool>? _canExecute;

        public AsyncCommand(Func<Task> execute, Func<bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecute?.Invoke() ?? true;
        }

        public async void Execute(object? parameter)
        {
            try
            {
                await _execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Command execution failed with exception: {ex.GetType().Name}, message: {ex.Message}");
            }
        }

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b)
            {
                return b ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is Visibility v && v == Visibility.Visible;
        }
    }
}