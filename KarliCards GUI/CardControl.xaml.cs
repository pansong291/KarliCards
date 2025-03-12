using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SuitEnum = CardLib.Suit;
using RankEnum = CardLib.Rank;
using CardClass = CardLib.Card;

namespace KarliCards_GUI;

public partial class CardControl: UserControl {
    public static DependencyProperty SuitProperty = DependencyProperty.Register(nameof(Suit), typeof(SuitEnum),
        typeof(CardControl), new PropertyMetadata(SuitEnum.Club, OnSuitChanged));

    public static DependencyProperty RankProperty = DependencyProperty.Register(nameof(Rank), typeof(RankEnum),
        typeof(CardControl), new PropertyMetadata(RankEnum.Ace));

    public static DependencyProperty IsFaceUpProperty = DependencyProperty.Register(nameof(IsFaceUp), typeof(bool),
        typeof(CardControl), new PropertyMetadata(true, OnIsFaceUpChanged));

    private CardClass _card;

    public SuitEnum Suit {
        get => (SuitEnum) GetValue(SuitProperty);
        set => SetValue(SuitProperty, value);
    }

    public RankEnum Rank {
        get => (RankEnum) GetValue(RankProperty);
        set => SetValue(RankProperty, value);
    }

    public bool IsFaceUp {
        get => (bool) GetValue(IsFaceUpProperty);
        set => SetValue(IsFaceUpProperty, value);
    }

    public CardClass Card {
        get => _card;
        set {
            _card = value;
            Suit = value.suit;
            Rank = value.rank;
        }
    }

    public CardControl() {
        InitializeComponent();
    }

    public CardControl(CardClass card) {
        InitializeComponent();
        Card = card;
    }

    private void SetTextColor() {
        var color = (Suit == SuitEnum.Club || Suit == SuitEnum.Spade) ? Colors.Black : Colors.Red;
        SuitLabel.Foreground = RankLabel.Foreground = RankLabelInverted.Foreground = new SolidColorBrush(color);
    }

    private static void OnSuitChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
        (d as CardControl)?.SetTextColor();
    }

    private static void OnIsFaceUpChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
        var cc = d as CardControl;
        if (cc is null) return;
        cc.SuitLabel.Visibility = cc.RankLabel.Visibility = cc.RankLabelInverted.Visibility =
            cc.TopRightImage.Visibility = cc.BottomLeftImage.Visibility =
                cc.IsFaceUp ? Visibility.Visible : Visibility.Hidden;
    }
}
