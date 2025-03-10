using System.Collections;

namespace CardLib;

public class Cards: CollectionBase, ICloneable {
    public void Add(Card newCard) {
        List.Add(newCard);
    }

    public void Remove(Card oldCard) {
        List.Remove(oldCard);
    }

    public Card this[int cardIndex] {
        get { return (Card) List[cardIndex]; }
        set { List[cardIndex] = value; }
    }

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

    /// <summary>
    /// Check to see if the Cards collection contains a particular card.
    /// This calls the Contains() method of the ArrayList for the collection,
    /// which you access through the InnerList property.
    /// 检查 Cards 集合是否包含特定的卡片。
    /// 此方法调用集合所对应 ArrayList 的 Contains() 方法，可通过 InnerList 属性访问该 ArrayList。
    /// </summary>
    public bool Contains(Card card) => InnerList.Contains(card);

    public object Clone() {
        Cards newCards = new Cards();
        foreach (Card sourceCard in List) {
            newCards.Add((Card) sourceCard.Clone());
        }
        return newCards;
    }
}
