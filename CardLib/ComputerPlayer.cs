namespace CardLib;

[Serializable]
public class ComputerPlayer: Player {
    private Random random = new();

    public ComputerSkillLevel Skill { get; set; }

    public override string PlayerName => $"Computer {Index}";

    /// <summary>
    /// 执行摸牌
    /// </summary>
    public void PerformDraw(Deck deck, Card availableCard) {
        switch (Skill) {
            case ComputerSkillLevel.Dumb:
                DrawCard(deck);
                break;
            default:
                DrawBestCard(deck, availableCard, Skill == ComputerSkillLevel.Cheats);
                break;
        }
    }

    /// <summary>
    /// 执行弃牌
    /// </summary>
    public void PerformDiscard(Deck deck) {
        switch (Skill) {
            case ComputerSkillLevel.Dumb:
                int discardIndex = random.Next(Hand.Count);
                DiscardCard(Hand[discardIndex]);
                break;
            default:
                DiscardWorstCard();
                break;
        }
    }

    private void DrawBestCard(Deck deck, Card availableCard, bool cheat = false) {
        var bestSuit = CalculateBestSuit();
        if (availableCard.suit == bestSuit) AddCard(availableCard);
        else if (cheat == false) DrawCard(deck);
        else AddCard(deck.SelectCardOfSpecificSuit(bestSuit));
    }

    private void DiscardWorstCard() {
        var worstSuit = CalculateWorstSuit();
        foreach (Card card in Hand) {
            if (card.suit == worstSuit) {
                DiscardCard(card);
                break;
            }
        }
    }

    /// <summary>
    /// 找出牌最多的花色
    /// </summary>
    private Suit CalculateBestSuit() {
        Dictionary<Suit, List<Card>> cardSuits = new() {
            { Suit.Club, [] },
            { Suit.Diamond, [] },
            { Suit.Heart, [] },
            { Suit.Spade, [] }
        };
        int max = 0;
        Suit currentSuit = Suit.Club;

        foreach (Card card in Hand) {
            cardSuits[card.suit].Add(card);
            if (cardSuits[card.suit].Count > max) {
                max = cardSuits[card.suit].Count;
                currentSuit = card.suit;
            }
        }
        return currentSuit;
    }

    /// <summary>
    /// 找出牌最少的花色
    /// </summary>
    private Suit CalculateWorstSuit() {
        Dictionary<Suit, List<Card>> cardSuits = new() {
            { Suit.Club, [] },
            { Suit.Diamond, [] },
            { Suit.Heart, [] },
            { Suit.Spade, [] }
        };
        int min = Hand.Count;
        Suit currentSuit = Suit.Club;

        foreach (Card card in Hand) {
            cardSuits[card.suit].Add(card);
        }
        foreach (var item in cardSuits) {
            if (item.Value.Count > 0 && item.Value.Count < min) {
                min = item.Value.Count;
                currentSuit = item.Key;
            }
        }
        return currentSuit;
    }
}
