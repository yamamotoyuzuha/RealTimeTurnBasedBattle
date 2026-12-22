using UnityEngine;

/// <summary>
/// 選択画面でのキャラクターモデルの表示・非表示を管理
/// </summary>
public class SelectCharacterModelDisplay : MonoBehaviour
{
    [SerializeField] private CharacterModelManager _characterModelManager;
    [Header("生成場所"), SerializeField] private Transform _generateSelectPoint;

    public CharacterTitleData CurrentSelectModel { get; private set; }
    
    /// <summary>
    /// 選択画面でのキャラクターモデルの表示・非表示
    /// </summary>
    /// <param name="characterTitleData">キャラクターデータ</param>
    public void DisplaySelectCharacterModel(CharacterTitleData characterTitleData)
    {
        HideCurrentModel();
        // 選択中のキャラクターを更新
        CurrentSelectModel = characterTitleData;
        // 空きスロットであれば、生成も取得も行わない
        if (CurrentSelectModel == null) return;
        // 新しいモデルを取得・生成
        var nextModel = _characterModelManager.GetOrCreateCharacterModel(CurrentSelectModel, _generateSelectPoint);
        if (nextModel == null) return;
        nextModel.transform.localPosition = Vector3.zero;
        nextModel.transform.localRotation = Quaternion.identity;
        // 選択画面が表示されているときだけ、モデルを表示
        if (!_generateSelectPoint.gameObject.activeInHierarchy)
        {
            nextModel.SetActive(false);
            return;
        }

        PlaySelectionCharacterAnimation(true);
    }
    
    /// <summary>
    /// 現在表示しているモデルを非表示
    /// </summary>
    private void HideCurrentModel()
    {
        if (CurrentSelectModel == null) return;

        var currentModel = _characterModelManager.GetCharacterModel(CurrentSelectModel, _generateSelectPoint);
        if (currentModel != null) currentModel.SetActive(false);
    }
    
    /// <summary>
    /// モデルの表示切り替え
    /// </summary>
    /// <param name="flag">true：表示　false：非表示</param>
    public void DisplaySwitch(bool flag)
    {
        _generateSelectPoint.gameObject.SetActive(flag);
        PlaySelectionCharacterAnimation(flag);
    }
    
    /// <summary>
    /// 選択中キャラクターのアニメーション再生
    /// </summary>
    private void PlaySelectionCharacterAnimation(bool flag)
    {
        if(!flag || CurrentSelectModel == null) return;

        var model = _characterModelManager.GetCharacterModel(CurrentSelectModel, _generateSelectPoint);
        model.SetActive(true);
        var anim = _characterModelManager.GetCharacterAnimation(CurrentSelectModel, _generateSelectPoint);
        anim?.SetSelectionAnimation();
    }
}
