using UnityEngine;

public abstract class BaseCharacterAnimation : MonoBehaviour
{
    private Animator Animator { get; set; }

    protected virtual void Awake()
    {
        Initialize();
    }

    /// <summary>
    /// 初期化
    /// </summary>
    private void Initialize()
    {
        if(Animator != null) return;
        Animator = GetComponent<Animator>();
    }

    protected void SetBool(int hash, bool value)
    {
        if(Animator == null) Initialize();
        if(Animator == null) return;
        Animator.SetBool(hash, value);
    }

    protected void SetTrigger(int hash)
    {
        if(Animator == null) Initialize();
        if(Animator == null) return;
        Animator.SetTrigger(hash);
    }
}
