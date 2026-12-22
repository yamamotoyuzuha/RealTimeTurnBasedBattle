using UnityEngine;

/// <summary>
/// 編成画面でのキャラクターモデルの表示・非表示を管理
/// </summary>
public class FormationCharacterModelDisplay : MonoBehaviour
{
    [SerializeField] private CharacterModelManager _characterModelManager;
    [Header("生成場所のルート"), SerializeField] private GameObject _generateRoot;
    [Header("生成場所"), SerializeField] private Transform[] _generateFormationPositions;
    /// <summary>
    /// モデルの生成場所
    /// </summary>
    public Transform[] GenerateFormationPositions => _generateFormationPositions;
    
    private CharacterTitleData[] _currentDisplayFormationModels; // 編成画面で表示中のモデル
   
    private void Awake()
    {
        _currentDisplayFormationModels = new CharacterTitleData[_generateFormationPositions.Length];
    }

    /// <summary>
    /// 編成画面でのキャラクターモデルの表示・非表示
    /// </summary>
    /// <param name="characterTitleData">編成画面で選択したキャラクター</param>
    /// <param name="slotIndex">枠のインデックス</param>
    public void DisplayFormationCharacterModel(CharacterTitleData characterTitleData, int slotIndex)
    {
        var parent = _generateFormationPositions[slotIndex];
        var currentData = _currentDisplayFormationModels[slotIndex];
        // 現在表示しているモデルを非表示にする
        if (currentData != null)
        {
            var currentModel = _characterModelManager.GetCharacterModel(currentData, parent);
            if (currentModel != null) currentModel.SetActive(false);
        }
        
        // 空きスロットであれば、生成も取得も行わない
        if (characterTitleData == null)
        {
            _currentDisplayFormationModels[slotIndex] = null;
            return;
        }

        // 新しいモデルを取得
        var nextModel = _characterModelManager.GetOrCreateCharacterModel(characterTitleData, parent);
        if (nextModel == null) return;
        nextModel.transform.localPosition = Vector3.zero;
        nextModel.transform.localRotation = Quaternion.identity;
        _currentDisplayFormationModels[slotIndex] = characterTitleData;
        // 編成画面が表示されているときだけ、モデルを表示
        if (!_generateRoot.activeSelf)
        {
            nextModel.SetActive(false);
            return;
        }
        nextModel.SetActive(true);
        // アニメーション再生
        var anim = _characterModelManager.GetCharacterAnimation(characterTitleData, parent);
        anim?.SetFormationAnimation();
    }

    /// <summary>
    /// モデルの表示切り替え
    /// </summary>
    /// <param name="flag">true：表示　false：非表示</param>
    public void DisplaySwitch(bool flag)
    {
        _generateRoot.SetActive(flag);
        PlayFormationCharacterAnimation(flag);
    }

    /// <summary>
    /// 編成キャラクターのアニメーション再生
    /// </summary>
    private void PlayFormationCharacterAnimation(bool flag)
    {
        if(!flag) return;

        for (int i = 0; i < _currentDisplayFormationModels.Length; i++)
        {
            var data = _currentDisplayFormationModels[i];
            if(data == null) continue;
            var parent = _generateFormationPositions[i];
            var model = _characterModelManager.GetCharacterModel(data, parent);
            if(model == null) continue;
            
            // アニメーション再生
            model.SetActive(true);
            var anim = _characterModelManager.GetCharacterAnimation(data, parent);
            anim?.SetFormationAnimation();
        }
    }
}
