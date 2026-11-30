using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;


namespace MemoryMatch
{
    public partial class MenuPage : Page
    {
        public MenuPage()
        {
            InitializeComponent();
        }
        int diffucult = 1;
        int theme = 1;
        int mode = 1;

        private void DiffucultyBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton toggleButton)
            {
                switch (toggleButton.Name)
                {
                    case "Easy":
                        Easy.IsChecked = true;
                        diffucult = 1;
                        Medium.IsChecked = false;
                        Hard.IsChecked = false;
                        break;
                    case "Medium":
                        Easy.IsChecked = false;
                        Medium.IsChecked = true;
                        diffucult = 2;
                        Hard.IsChecked = false;
                        break;
                    case "Hard":
                        Easy.IsChecked = false;
                        Medium.IsChecked = false;
                        Hard.IsChecked = true;
                        diffucult = 3;
                        break;
                }
            }
        }

        private void ThemeBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton toggleButton)
            {
                switch (toggleButton.Name)
                {
                    case "Emojis":
                        Emojis.IsChecked = true;
                        theme = 1;
                        Animals.IsChecked = false;
                        Nature.IsChecked = false;
                        break;
                    case "Animals":
                        Emojis.IsChecked = false;
                        Animals.IsChecked = true;
                        theme = 2;
                        Nature.IsChecked = false;
                        break;
                    case "Nature":
                        Emojis.IsChecked = false;
                        Animals.IsChecked = false;
                        Nature.IsChecked = true;
                        theme = 3;
                        break;
                }
            }
        }

        private void ModeBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton toggleButton)
            {
                switch (toggleButton.Name)
                {
                    case "Single":
                        Single.IsChecked = true;
                        mode = 1;
                        Multi.IsChecked = false;
                        break;
                    case "Multi":
                        Single.IsChecked = false;
                        Multi.IsChecked = true;
                        mode = 2;
                        break;
                }
            }
        }

        private void StartBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GamePage());
        }
    }
}
