using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace MemoryMatch
{
    public partial class GamePage : Page
    {
        public GamePage(int difficulty, int theme)
        {
            InitializeComponent();

            this.difficulty = difficulty;
            this.theme = theme;

            ApplyTheme();

            CreateCards();
            RandomizeCards();
            CreateButtons();

            dispatcherTimer = new DispatcherTimer();
            dispatcherTimer.Interval = TimeSpan.FromSeconds(1);
            dispatcherTimer.Tick += DispatcherTimer_Tick;
            
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }

        bool isPaused = false;
        bool gameStarted = false;
        List<Card> cards = new List<Card>();
        List<Card> flippedCards = new List<Card>();

        public void RandomizeCards()
        {
            Random random = new Random();
            for (int i = 0; i < cards.Count; i++)
            {
                int randomIndex = random.Next(cards.Count);
                Card temp = cards[i];

                cards[i] = cards[randomIndex];
                cards[randomIndex] = temp;
            }
        }

        DispatcherTimer dispatcherTimer;
        DispatcherTimer timer;
        int second;
        int difficulty;
        int theme;
        int mode;

        private void Card_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            Card card = (Card)btn.DataContext;
            

            if (flippedCards.Count == 2)
                return;

            if (card.IsFlipped == true || card.IsMatched == true)
                return;

            gameStarted = true;
            timer.Start();

            card.IsFlipped = true;
            btn.Content = card.Value;
            flippedCards.Add(card);
            if (flippedCards.Count == 2)
            {
                CountMoves();
                if (flippedCards[0].Value == flippedCards[1].Value)
                {
                    flippedCards[0].IsMatched = true;
                    flippedCards[1].IsMatched = true;
                    flippedCards.Clear();
                    if (cards.All(c => c.IsMatched))
                    {
                        timer.Stop();

                        string finalTime = Time.Text;
                        int finalMoves = count;

                        VictoryPage victoryPage = new VictoryPage();
                        victoryPage.SetResults(finalTime, finalMoves, difficulty, theme);
                        NavigationService.Navigate(victoryPage);
                    }
                }
                else
                {
                    dispatcherTimer.Start();
                }
            }
        }
        private void DispatcherTimer_Tick(object sender, EventArgs e)
        {
            dispatcherTimer.Stop();

            flippedCards[0].IsFlipped = false;
            flippedCards[1].IsFlipped = false;

            for (int i = 0; i < cards.Count; i++)
            {
                Button button = (Button)CardsPanel.Children[i];
                if (cards[i] == flippedCards[0] || cards[i] == flippedCards[1])
                    button.Content = "?";
            }

            flippedCards.Clear();
        }
        int count = 0;
        public void CountMoves()
        {
            if (flippedCards.Count == 2)
            {
                count++;
                Count.Text = count.ToString("00");
            }
        }
        
        private void Timer_Tick(object sender, EventArgs e)
        {
            second++;
            if (second < 60)
                Time.Text = second.ToString("00:00");
            else
                Time.Text = (second / 60).ToString("00") + ":" + (second % 60).ToString("00");
        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            if (gameStarted == false)
                return;

            if (isPaused == false)
            {
                isPaused = true;
                timer.Stop();
                dispatcherTimer.Stop();

                CardsPanel.IsHitTestVisible = false;
                PauseButton.Content = "Resume";
            }
            else
            {
                isPaused = false;

                CardsPanel.IsHitTestVisible = true;
                PauseButton.Content = "Pause";

                timer.Start();

                if (flippedCards.Count == 2)
                    dispatcherTimer.Start();
            }
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MenuPage());
        }

        private void CreateCards()
        {
            string[] values =
            {
                "🍓", "🍌", "🍒", "🍇", "🍉", "🍍", "🥝", "🥭",
                "🐙", "🦄", "🍊", "🌷", "🐬", "🍪", "🎈", "🍎",
                "🍑", "🍋", "🥑", "🍄", "🧸", "🐱", "🐶", "🦋",
                "🌙", "⭐", "💜", "🌹", "🐸", "🐼", "🦊", "🐯"
            }; 

            string[] animals =
            {
                "🐶", "🐱", "🐭", "🐹", "🐰", "🦊", "🐻", "🐼",
                "🐨", "🐯", "🦁", "🐮", "🐷", "🐸", "🐵", "🐔",
                "🐧", "🐦", "🦆", "🦉", "🦇", "🐺", "🐗", "🐴",
                "🦄", "🐝", "🪲", "🐢", "🐍", "🦎", "🐬", "🐙"
            };

            string[] nature =
            {
                "🌲", "🌳", "🌴", "🌵", "🌱", "🌿", "☘️", "🍀",
                "🎍", "🪴", "🌾", "🌻", "🌼", "🌷", "🌹", "🥀",
                "🌺", "🌸", "💐", "🍁", "🍂", "🍃", "🍄", "🌰",
                "🌎", "🌍", "🌏", "🌙", "⭐", "☀️", "🌈", "❄️"
            };

            if (theme == 2)
                values = animals;
            else if (theme == 3)
                values = nature;

            int pairCount = 8;

            if (difficulty == 2)
                pairCount = 18;
            else if (difficulty == 3)
                pairCount = 32;

            for (int i = 0; i < pairCount; i++)
            {
                cards.Add(new Card { Value = values[i], IsFlipped = false, IsMatched = false });
                cards.Add(new Card { Value = values[i], IsFlipped = false, IsMatched = false });
            }
        }

        private void CreateButtons()
        {
            int cardSize = 100;

            if (difficulty == 2)
                cardSize = 64;
            else if (difficulty == 3)
                cardSize = 47;

            for (int i = 0; i < cards.Count; i++)
            {
                Button button = new Button();
                button.Style = (Style)FindResource("Card");
                button.Width = cardSize;
                button.Height = cardSize;
                button.Content = "?";
                button.FontSize = 32;
                button.Margin = new Thickness(3);
                button.FontWeight = FontWeights.Bold;
                button.DataContext = cards[i];
                button.Click += Card_Click;
                CardsPanel.Children.Add(button);
            }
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