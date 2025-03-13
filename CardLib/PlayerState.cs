namespace CardLib;

[Serializable]
public enum PlayerState {
    Inactive,
    Active,

    /// <summary>
    /// 必须弃牌
    /// </summary>
    MustDiscard,
    Winner,
    Loser
}
