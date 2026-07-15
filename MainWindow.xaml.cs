using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using Casino.Game;

namespace Casino
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MediaPlayer _bgmPlayer;
        private bool _menuActive = true;
        private Deck _deck;
        private Hand _player;
        private Hand _dealer;
        private bool _roundInProgress = false;
        private int _bankroll = 1000;
        private const int BufferW = 160;
        private const int BufferH = 120;

        public MainWindow()
        {
            InitializeComponent();
            _player = new Hand();
            _dealer = new Hand();
            _bgmPlayer = new MediaPlayer();
            TryLoadBackgroundMusic();
            RenderTable();
            UpdateUiLabels();
        }

        private void BtnDeal_Click(object sender, RoutedEventArgs e)
        {
            if (_roundInProgress) return;
            _deck = new Deck();
            _deck.Shuffle();
            _player.Clear();
            _dealer.Clear();

            // initial deal
            _player.Add(_deck.Draw());
            _dealer.Add(_deck.Draw());
            _player.Add(_deck.Draw());
            _dealer.Add(_deck.Draw());

            _roundInProgress = true;
            BtnDeal.IsEnabled = false;
            BtnHit.IsEnabled = true;
            BtnStand.IsEnabled = true;
            LblMessage.Text = "Spiel läuft: Hit oder Stand";
            RenderTable();
            UpdateUiLabels();
            // small pop animation
            AnimateGameImagePop();
        }

        private void BtnHit_Click(object sender, RoutedEventArgs e)
        {
            if (!_roundInProgress) return;
            _player.Add(_deck.Draw());
            RenderTable();
            UpdateUiLabels();

            if (_player.IsBust())
            {
                EndRound("Player busts! Dealer gewinnt.");
            }
        }

        private void BtnStand_Click(object sender, RoutedEventArgs e)
        {
            if (!_roundInProgress) return;
            // dealer plays
            while (_dealer.BestValue() < 17)
            {
                _dealer.Add(_deck.Draw());
            }

            // determine winner
            int playerVal = _player.BestValue();
            int dealerVal = _dealer.BestValue();

            if (_dealer.IsBust())
            {
                _bankroll += 100;
                EndRound("Dealer busts! Spieler gewinnt.");
            }
            else if (playerVal > dealerVal)
            {
                _bankroll += 100;
                EndRound("Spieler gewinnt.");
            }
            else if (playerVal < dealerVal)
            {
                _bankroll -= 100;
                EndRound("Dealer gewinnt.");
            }
            else
            {
                EndRound("Unentschieden.");
            }
        }

        private void EndRound(string message)
        {
            _roundInProgress = false;
            BtnDeal.IsEnabled = true;
            BtnHit.IsEnabled = false;
            BtnStand.IsEnabled = false;
            LblMessage.Text = message;
            RenderTable();
            UpdateUiLabels();
        }

        private void AnimateGameImagePop()
        {
            var st = GameImage.RenderTransform as ScaleTransform;
            if (st == null) return;
            var da = new DoubleAnimation(1.15, 1.0, new Duration(TimeSpan.FromMilliseconds(200))) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };
            st.ScaleX = 1.15;
            st.ScaleY = 1.15;
            st.BeginAnimation(ScaleTransform.ScaleXProperty, da);
            st.BeginAnimation(ScaleTransform.ScaleYProperty, da);
        }

        private void TryLoadBackgroundMusic()
        {
            try
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "Assets", "music.mp3");
                if (File.Exists(path))
                {
                    _bgmPlayer.Open(new Uri(path));
                    _bgmPlayer.MediaEnded += (s, e) => _bgmPlayer.Position = TimeSpan.Zero;
                    _bgmPlayer.Volume = 0.5;
                }
            }
            catch { /* ignore */ }
        }

        private void PlayBackgroundMusic()
        {
            try
            {
                if (_bgmPlayer != null && _bgmPlayer.Source != null)
                {
                    _bgmPlayer.Play();
                }
            }
            catch { }
        }

        private void StopBackgroundMusic()
        {
            try { _bgmPlayer?.Stop(); } catch { }
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            MainMenu.Visibility = Visibility.Collapsed;
            _menuActive = false;
            PlayBackgroundMusic();
        }

        private void BtnOptions_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Optionen: Lautstärke und Grafikmodus (Platzhalter)", "Options", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void UpdateUiLabels()
        {
            LblBankroll.Text = $"Bankroll: {_bankroll}";
            LblPlayerHand.Text = $"Player ({_player.BestValue()}): {string.Join(" ", _player.Cards.Select(c => c.ToString()))}";
            LblDealerHand.Text = $"Dealer ({(_roundInProgress ? "?" : _dealer.BestValue().ToString())}): {string.Join(" ", _dealer.Cards.Select(c => c.ToString()))}";
        }

        private void RenderTable()
        {
            var dv = new DrawingVisual();
            using (var dc = dv.RenderOpen())
            {
                // Background
                dc.DrawRectangle(Brushes.DarkGreen, null, new Rect(0, 0, BufferW, BufferH));

                // Draw dealer area
                DrawHand(dc, _dealer, 8, 8, hideHole: _roundInProgress);

                // Draw player area
                DrawHand(dc, _player, 8, 64, hideHole: false);

                // Small footer text
                var pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
                var ft = new FormattedText("Pixel Casino - Blackjack",
                    CultureInfo.InvariantCulture,
                    FlowDirection.LeftToRight,
                    new Typeface("Consolas"), 6, Brushes.White, pixelsPerDip);
                dc.DrawText(ft, new Point(4, BufferH - 12));
            }

            var rtb = new RenderTargetBitmap(BufferW, BufferH, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(dv);
            GameImage.Source = rtb;
            // ensure nearest neighbor scaling
            RenderOptions.SetBitmapScalingMode(GameImage, BitmapScalingMode.NearestNeighbor);
        }

        private void DrawHand(DrawingContext dc, Hand hand, double startX, double startY, bool hideHole)
        {
            double cw = 28, ch = 40, gap = 6;
            for (int i = 0; i < hand.Cards.Count; i++)
            {
                double x = startX + i * (cw + gap);
                double y = startY;
                var card = hand.Cards[i];
                bool faceDown = false;
                if (hideHole && i == 1)
                {
                    faceDown = true;
                }
                DrawCard(dc, x, y, cw, ch, card, faceDown);
            }
        }

        private void DrawCard(DrawingContext dc, double x, double y, double w, double h, Card card, bool faceDown)
        {
            var rect = new Rect(x, y, w, h);
            if (faceDown)
            {
                dc.DrawRoundedRectangle(Brushes.Navy, new Pen(Brushes.Black, 1), rect, 2, 2);
                // pattern
                for (double yy = y + 2; yy < y + h - 2; yy += 4)
                {
                    dc.DrawLine(new Pen(Brushes.LightBlue, 1), new Point(x + 2, yy), new Point(x + w - 2, yy));
                }
                return;
            }

            // face
            dc.DrawRoundedRectangle(Brushes.White, new Pen(Brushes.Black, 1), rect, 2, 2);
            // suit color
            Brush suitBrush = (card.Suit == Game.Suit.Hearts || card.Suit == Game.Suit.Diamonds) ? Brushes.Red : Brushes.Black;

            var pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
            var ftRank = new FormattedText(card.RankString,
                CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Consolas"), 10, suitBrush, pixelsPerDip);
            dc.DrawText(ftRank, new Point(x + 3, y + 2));

            var ftSuit = new FormattedText(card.SuitString,
                CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Consolas"), 10, suitBrush, pixelsPerDip);
            dc.DrawText(ftSuit, new Point(x + 3, y + 14));
        }
    }
}
