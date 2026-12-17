using UnityEngine;

public abstract class BaseCharacterAnimation : MonoBehaviour
{
    private Animator Animator { get; set; }

    protected virtual void Awake()
    {
        Animator = GetComponent<Animator>();
    }

    protected void SetBool(int hash, bool value)
    {
        Animator.SetBool(hash, value);
    }

    protected void SetTrigger(int hash)
    {
        Animator.SetTrigger(hash);
    }
}
