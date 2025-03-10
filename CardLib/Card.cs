namespace CardLib;

/// <summary>
/// 表示一张标准的扑克牌，包含梅花、方块、红心和黑桃，顺序是从 A 到 K。
/// </summary>
public class Card: ICloneable {
    public readonly Suit suit;
    public readonly Rank rank;

    public Card(Suit suit, Rank rank) {
        this.suit = suit;
        this.rank = rank;
    }

    private Card() {
    }

    public object Clone() => MemberwiseClone();

    public override string ToString() {
        return "The " + rank + " of " + suit + "s";
    }
}
