/// <summary>
/// アウトゲーム用のアニメーション
/// </summary>
public class OutGameAnimation : BaseCharacterAnimation
{
    /// <summary>
    /// ホーム画面のアニメーション再生
    /// </summary>
    public void SetHomeAnimation()
    {
        SetBool(AnimationParameters.OutGameAnimation.Home, true);
    }
    
    /// <summary>
    /// 編成画面のアニメーション再生
    /// </summary>
    public void SetFormationAnimation()
    {
        SetBool(AnimationParameters.OutGameAnimation.Formation, true);
        SetBool(AnimationParameters.OutGameAnimation.Selection, false);
    }

    /// <summary>
    /// 選択画面のアニメーション再生
    /// </summary>
    public void SetSelectionAnimation()
    {
        SetBool(AnimationParameters.OutGameAnimation.Selection, true);
        SetBool(AnimationParameters.OutGameAnimation.Formation, false);
    }
}
