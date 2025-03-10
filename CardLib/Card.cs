namespace CardLib;

/// <summary>
/// 表示一张标准的扑克牌，包含梅花、方块、红心和黑桃，顺序是从 A 到 K。
/// </summary>
public class Card: ICloneable {
    /// <summary>
    /// Flag for trump usage. If true, trumps are valued higher than cards of other suits.
    /// 是否启用王牌标志。若为 true，王牌花色将比其他花色的牌价值更高。
    /// </summary>
    public static bool useTrumps = false;

    /// <summary>
    /// Trump suit to use if useTrumps is true.
    /// 当 useTrumps 为 true 时，指定的王牌花色。
    /// </summary>
    public static Suit trump = Suit.Club;

    /// <summary>
    /// Flag that determines whether aces are higher than kings or lower than deuces.
    /// 确定 A 牌是否被视为高于 K 牌或低于 2 牌的标志。
    /// </summary>
    public static bool isAceHigh = true;

    public readonly Suit suit;
    public readonly Rank rank;

    public Card(Suit suit, Rank rank) {
        this.suit = suit;
        this.rank = rank;
    }

    private Card() {
    }

    public static bool operator ==(Card? a, Card? b) => a?.suit == b?.suit && a?.rank == b?.rank;

    public static bool operator !=(Card? a, Card? b) => !(a == b);

    public override bool Equals(object? obj) => this == obj as Card;

    public override int GetHashCode() => 13 * (int)suit + (int)rank;

    public static bool operator >(Card a, Card b) {
        if (a.suit == b.suit) {
            if (a.rank == b.rank) return false;
            if (isAceHigh) {
                if (a.rank == Rank.Ace) return true;
                if (b.rank == Rank.Ace) return false;
            }
            return a.rank > b.rank;
        }
        // 花色不同时，不论点数，王牌花色总是胜出
        if (useTrumps && b.suit == trump) return false;
        // 花色不同且没有王牌花色，先出的牌胜出
        return true;
    }

    public static bool operator <(Card a, Card b) => !(a >= b);

    public static bool operator >=(Card a, Card b) => a == b || a > b;

    public static bool operator <=(Card a, Card b) => !(a > b);

    public object Clone() => MemberwiseClone();

    public override string ToString() {
        return "The " + rank + " of " + suit + "s";
    }
}
