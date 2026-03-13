namespace MAUI
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;
            ResetBtn.IsVisible = true;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }

        private void OnResetClicked(object sender, EventArgs e)
        {
            count = 0;
            ResetBtn.IsVisible = false;
            CounterBtn.Text = "Click me";
        }
    }
}
