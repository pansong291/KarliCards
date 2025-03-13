namespace CardLib;

public class Cards: List<Card>, ICloneable {
    /// <summary>
    /// Utility method for copying card instances into another Cards instance; used in Deck.Shuffle().
    /// This implementation assumes that source and target collections are the same size.
    /// 复制 card 实例到另一个 Cards 实例的工具函数。在 Deck.Shuffle() 中使用。
    /// 此实现假定源和目标集合拥有相同大小。
    /// </summary>
    public void CopyTo(Cards targetCards) {
        for (int index = 0; index < this.Count; index++) {
            targetCards[index] = this[index];
        }
    }

    public object Clone() {
        Cards newCards = new Cards();
        foreach (Card sourceCard in this) {
            newCards.Add((Card) sourceCard.Clone());
        }
        return newCards;
    }
}
