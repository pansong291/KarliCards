using System.ComponentModel;

namespace CardLib;

[Serializable]
public class Player: INotifyPropertyChanged {
    public int Index { get; set; }
    protected Cards Hand { get; set; }
    private string _name;
    private PlayerState _state;

    public event EventHandler<CardEventArgs>? OnCardDiscarded;
    public event EventHandler<PlayerEventArgs>? OnPlayerHasWon;

    public PlayerState State {
        get => _state;
        set {
            _state = value;
            OnPropertyChanged(nameof(State));
        }
    }

    public virtual string PlayerName {
        get => _name;
        set {
            _name = value;
            OnPropertyChanged(nameof(PlayerName));
        }
    }

    public void AddCard(Card card) {
        Hand.Add(card);
        if (Hand.Count > 7) State = PlayerState.MustDiscard;
    }

    /// <summary>
    /// 摸牌
    /// </summary>
    public void DrawCard(Deck deck) {
        AddCard(deck.Draw());
    }

    /// <summary>
    /// 弃牌
    /// </summary>
    public void DiscardCard(Card card) {
        Hand.Remove(card);
        if (HasWon) OnPlayerHasWon?.Invoke(this, new PlayerEventArgs { Player = this, State = PlayerState.Winner });
        OnCardDiscarded?.Invoke(this, new CardEventArgs { Card = card });
    }

    /// <summary>
    /// 分发新手牌
    /// </summary>
    public void DrawNewHand(Deck deck) {
        Hand = [];
        for (int i = 0; i < 7; i++) Hand.Add(deck.Draw());
    }


    public bool HasWon {
        get {
            // 判断是否是 7 张同花
            if (Hand.Count != 7) return false;
            var suit = Hand[0].suit;
            for (int i = 1; i < Hand.Count; i++)
                if (suit != Hand[i].suit)
                    return false;
            return true;
        }
    }

    public Cards GetCards() {
        return Hand.Clone() as Cards;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
