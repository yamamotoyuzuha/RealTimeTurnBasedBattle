using UnityEngine;
using Cysharp.Threading.Tasks;

/// <summary>
/// 必殺技のベースクラス
/// </summary>
public abstract class UltimateBaseData : ScriptableObject
{
    [Header("必殺技の名前")] 
    [SerializeField] private string _ultName;

    /// <summary>
    /// 必殺技発動時の演出
    /// </summary>
    public abstract void PlayCutIn();
    
    /// <summary>
    /// 必殺技の実行
    /// </summary>
    /// <param name="context">必殺技の実行に必要な情報</param>
    public abstract UniTask Execute(UltimateExecutionContext context);

    /// <summary>
    /// 必殺技の終了
    /// </summary>
    public abstract void End();
}
