using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MemoryMatch
{
    public partial class VictoryPage : Page
    {
        public VictoryPage()
        {
            InitializeComponent();
        }

        int difficulty;
        int theme;

        private void PlayAgain_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GamePage(difficulty, theme));
        }

        private void MainMenu_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MenuPage());
        }

        public void SetResults(string time, int moves, int difficulty, int theme)
        {
            FinalTime.Text = time;
            FinalMoves.Text = moves.ToString("00");

            this.difficulty = difficulty;
            this.theme = theme;

            ApplyTheme();
        }
        private void ApplyTheme()
        {
            string background = "#DCE8F5";
            string panel = "#F4F8FC";
            string card = "#A9C9EB";
            string text = "#24466B";
            string muted = "#526F8D";
            string border = "#7899BB";

            if (theme == 2)
            {
                background = "#EFE1D1";
                panel = "#FAF3EA";
                card = "#CBAA85";
                text = "#60452F";
                muted = "#92765C";
                border = "#B89570";
            }
            else if (theme == 3)
            {
                background = "#D5E5D5";
                panel = "#EFF6EC";
                card = "#78A982";
                text = "#204B35";
                muted = "#52785D";
                border = "#679172";
            }

            Resources["ThemeBackgroundBrush"] = GetBrush(background);
            Resources["ThemePanelBrush"] = GetBrush(panel);
            Resources["ThemeCardBrush"] = GetBrush(card);
            Resources["ThemeTextBrush"] = GetBrush(text);
            Resources["ThemeMutedBrush"] = GetBrush(muted);
            Resources["ThemeBorderBrush"] = GetBrush(border);
        }

        private SolidColorBrush GetBrush(string hex)
        {
            byte r = Convert.ToByte(hex.Substring(1, 2), 16);
            byte g = Convert.ToByte(hex.Substring(3, 2), 16);
            byte b = Convert.ToByte(hex.Substring(5, 2), 16);

            return new SolidColorBrush(Color.FromRgb(r, g, b));
        }
    }
}