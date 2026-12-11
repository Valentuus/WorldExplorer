
namespace WorldExplorer.Controls
{
    public partial class BottomNavigationBar : ContentView
    {
        public static readonly BindableProperty ActiveTabProperty =
            BindableProperty.Create(
                nameof(ActiveTab),
                typeof(string),
                typeof(BottomNavigationBar),
                "",
                propertyChanged: (bindable, oldValue, newValue) =>
                {
                    ((BottomNavigationBar)bindable).UpdateSelection();
                });

        public string ActiveTab
        {
            get => (string)GetValue(ActiveTabProperty);
            set => SetValue(ActiveTabProperty, value);
        }

        public BottomNavigationBar()
        {
            InitializeComponent();
            UpdateSelection();
        }

        private void UpdateSelection()
        {
            if (NavGrid == null)
                return;

            foreach (Button button in NavGrid.Children.OfType<Button>())
            {
                bool selected = button.Text == ActiveTab;

                button.BackgroundColor = selected
                    ? Color.FromArgb("#E7DFFF")
                    : Colors.Transparent;

                button.SetAppThemeColor(
                    Button.TextColorProperty,
                    selected ? Color.FromArgb("#4D329F")
                             : Color.FromArgb("#645A80"),
                    selected ? Color.FromArgb("#4D329F")
                             : Color.FromArgb("#D1C9E6"));

                button.FontAttributes = selected
                    ? FontAttributes.Bold
                    : FontAttributes.None;
            }
        }

        private async void Navigation_Clicked(object sender, EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is string route)
            {
                if (button.Text != ActiveTab)
                {
                    await Shell.Current.GoToAsync($"//{route}");
                }
            }
        }
    }
}
