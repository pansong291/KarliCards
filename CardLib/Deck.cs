namespace CardLib;

/// <summary>
/// 表示一副完整的 52 张扑克牌。
/// </summary>
public class Deck: ICloneable {
    public event EventHandler LastCardDown;
    private Cards cards = new Cards();

    public Deck() {
        for (int suitVal = 0; suitVal < 4; suitVal++) {
            for (int rankVal = 1; rankVal < 14; rankVal++) {
                cards.Add(new Card((Suit) suitVal, (Rank) rankVal));
            }
        }
    }

    /// <summary>
    /// Nondefault constructor. Allows aces to be set high.
    /// 非默认构造函数。允许设置A牌为最高等级。
    /// </summary>
    public Deck(bool isAceHigh): this() {
        Card.isAceHigh = isAceHigh;
    }

    /// <summary>
    /// Nondefault constructor. Allows a trump suit to be used.
    /// 非默认构造函数。允许指定并使用王牌花色。
    /// </summary>
    public Deck(bool useTrumps, Suit trump): this() {
        Card.useTrumps = useTrumps;
        Card.trump = trump;
    }

    /// <summary>
    /// Nondefault constructor. Allows aces to be set high and a trump suit to be used.
    /// 非默认构造函数。允许同时设置A牌为最高等级并启用王牌花色。
    /// </summary>
    public Deck(bool isAceHigh, bool useTrumps, Suit trump): this() {
        Card.isAceHigh = isAceHigh;
        Card.useTrumps = useTrumps;
        Card.trump = trump;
    }

    private Deck(Cards newCards) {
        cards = newCards;
    }

    public Card GetCard(int cardNum) {
        if (cardNum >= 0 && cardNum <= 51) {
            if (cardNum == 51) LastCardDown?.Invoke(this, EventArgs.Empty);
            return cards[cardNum];
        }
        throw new CardOutOfRangeException(cards.Clone() as Cards);
    }

    public void Shuffle() {
        Cards newDeck = new Cards();
        bool[] assigned = new bool[52];
        Random sourceGen = new Random();
        for (int i = 0; i < 52; i++) {
            int sourceCard = 0;
            bool foundCard = false;
            while (foundCard == false) {
                sourceCard = sourceGen.Next(52);
                if (assigned[sourceCard] == false)
                    foundCard = true;
            }

            assigned[sourceCard] = true;
            newDeck.Add(cards[sourceCard]);
        }

        newDeck.CopyTo(cards);
    }

    public object Clone() {
        Deck newDeck = new Deck(cards.Clone() as Cards);
        return newDeck;
    }
}
