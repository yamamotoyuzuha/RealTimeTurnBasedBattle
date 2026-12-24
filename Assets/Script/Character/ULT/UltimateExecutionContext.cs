using System.Collections.Generic;

/// <summary>
/// 必殺技の実行に必要な情報
/// </summary>
public class UltimateExecutionContext
{
    /// <summary>
    /// 必殺技を実行するキャラクター
    /// </summary>
    public CharacterBaseStatus User { get; private set; }
    /// <summary>
    /// 味方キャラクター
    /// </summary>
    public IReadOnlyList<CharacterCombatSystem> Ally { get; private set; }
    /// <summary>
    /// 敵キャラクター
    /// </summary>
    public IReadOnlyList<CharacterCombatSystem> Enemies { get; private set; }
    
    public UltimateExecutionContext(CharacterBaseStatus user,
        IReadOnlyList<CharacterCombatSystem> ally, IReadOnlyList<CharacterCombatSystem> enemies)
    {
        User = user;
        Ally = ally;
        Enemies = enemies;
    }
}
