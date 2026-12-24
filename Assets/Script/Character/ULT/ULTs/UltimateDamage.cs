using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

/// <summary>
/// 必殺技：攻撃系
/// </summary>
[CreateAssetMenu(fileName = "UltimateDamage", menuName = "ScriptableObject/ULT/UltimateDamage")]
public class UltimateDamage : UltimateBaseData
{
    [Header("与えるダメージ量")]
    [SerializeField] private float _takeDamage;
    
    public override void PlayCutIn()
    {
        Debug.LogWarning("必殺技：PlayCutIn");
    }

    public override async UniTask Execute(UltimateExecutionContext context)
    {
        var damage = _takeDamage * context.User.Attack;
        var target = context.Enemies.FirstOrDefault();
        if (target != null) await target.TakeDamageAsync(damage);
    }

    public override void End()
    {
        Debug.LogWarning("必殺技：End");
    }
}
