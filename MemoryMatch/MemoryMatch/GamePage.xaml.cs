using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace MemoryMatch
{
    public partial class GamePage : Page
    {
        public GamePage()
        {
            InitializeComponent();

            RandomizeCards();
            for (int i = 0; i < cards.Count; i++)
            {
                Button button = (Button)CardsPanel.Children[i];
                button.DataContext = cards[i];
                button.Click += Card_Click;
            }

            dispatcherTimer = new DispatcherTimer();
            dispatcherTimer.Interval = TimeSpan.FromSeconds(1);
            dispatcherTimer.Tick += DispatcherTimer_Tick;
        }
        List<Card> cards = new List<Card>()
                {
                    new Card { Value = "🍓", IsFlipped = false, IsMatched = false },
                    new Card { Value = "🌈", IsFlipped = false, IsMatched = false },
                    new Card { Value = "⭐", IsFlipped = false, IsMatched = false },
                    new Card { Value = "💜", IsFlipped = false, IsMatched = false },
                    new Card { Value = "🍄", IsFlipped = false, IsMatched = false },
                    new Card { Value = "🧸", IsFlipped = false, IsMatched = false },
                    new Card { Value = "🌙", IsFlipped = false, IsMatched = false },
                    new Card { Value = "🦋", IsFlipped = false, IsMatched = false },
                    new Card { Value = "🍓", IsFlipped = false, IsMatched = false },
                    new Card { Value = "🌈", IsFlipped = false, IsMatched = false },
                    new Card { Value = "⭐", IsFlipped = false, IsMatched = false },
                    new Card { Value = "💜", IsFlipped = false, IsMatched = false },
                    new Card { Value = "🍄", IsFlipped = false, IsMatched = false },
                    new Card { Value = "🧸", IsFlipped = false, IsMatched = false },
                    new Card { Value = "🌙", IsFlipped = false, IsMatched = false },
                    new Card { Value = "🦋", IsFlipped = false, IsMatched = false },
                };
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

        private void Card_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            Card card = (Card)btn.DataContext;

            if (flippedCards.Count == 2)
                return;

            if (card.IsFlipped == true || card.IsMatched == true)
                return;

            card.IsFlipped = true;
            btn.Content = card.Value;
            flippedCards.Add(card);
            if (flippedCards.Count == 2)
            {
                if (flippedCards[0].Value == flippedCards[1].Value)
                {
                    flippedCards[0].IsMatched = true;
                    flippedCards[1].IsMatched = true;
                    flippedCards.Clear();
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
    }
}