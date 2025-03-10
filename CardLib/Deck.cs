namespace CardLib;

/// <summary>
/// 表示一副完整的 52 张扑克牌。
/// </summary>
public class Deck:ICloneable {
    private Cards cards = new Cards();

    public Deck() {
        for (int suitVal = 0; suitVal < 4; suitVal++) {
            for (int rankVal = 1; rankVal < 14; rankVal++) {
                cards.Add(new Card((Suit) suitVal, (Rank) rankVal));
            }
        }
    }

    private Deck(Cards newCards) {
        cards = newCards;
    }

    public Card GetCard(int cardNum) {
        if (cardNum >= 0 && cardNum <= 51)
            return cards[cardNum];
        else
            throw new ArgumentOutOfRangeException("cardNum", cardNum,
                "Value must be between 0 and 51.");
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
