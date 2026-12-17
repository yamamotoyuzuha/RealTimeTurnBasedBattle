using UnityEngine;

/// <summary>
/// パラメータのハッシュ値を一元管理
/// </summary>
public static class AnimationParameters
{
    /// <summary>
    /// アウトゲーム
    /// </summary>
    public static class OutGameAnimation
    {
        public static readonly int Home = Animator.StringToHash("Home");
        public static readonly int Formation = Animator.StringToHash("Formation");
        public static readonly int Selection = Animator.StringToHash("Selection");
    }
    
    /// <summary>
    /// インゲーム
    /// </summary>
    public static class InGameAnimation
    {
        
    }
}
