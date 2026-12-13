using System;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

/// <summary>
/// キャラクターの編成画面の管理
/// ・編成状態の変更
/// ・編成しているキャラクターの表示（モデル、名前等）
/// </summary>
public class CharacterFormationDisplay : MonoBehaviour
{
    [SerializeField] private FormationCharacterModelDisplay _formationCharacterModelDisplay;
    [SerializeField] private SelectCharacterModelDisplay _selectedCharacterModelDisplay;
    [SerializeField] private FormationCharacterListDisplay _formationCharacterListDisplay;
    [SerializeField] private FormationSlotDragController _formationSlotDragController;
    [SerializeField] private Camera _mainCamera;
    [Header("最大編成メンバー数"), SerializeField] private int _maximumFormation;
    [Header("現在の編成"), SerializeField] private List<FormationSlotData> _currentFormationData;
    [Header("UI")]
    [SerializeField] private Canvas _canvas;                         // キャンバス
    [SerializeField] private GameObject _formationButtonUI;          // 編成スロットのUI
    [SerializeField] private GameObject _formationSlotButtonPrefab;  // スロットのPrefab
    [SerializeField] private Vector3 _uiOffset = new (0, 1, 0);      // 編成スロットUIのオフセット
    private FormationSlotButton[] _formationSlotButtons; // 編成スロットUIの保持
    private int _currentSelectIndex = -1; // 現在、選択している編成枠
    
    
    // TODO：選択画面のカメラアングルを修正する
    // TODO：空きがあるところを選択すると、選択画面でエラーがでるから修正する
    // TODO：上記を修正すれば、編成画面、選択画面の処理自体は修正完了
    

    /// <summary>
    /// 選択画面を押したときの処理
    /// </summary>
    public event Action OnCharacterSelectionStarted;
    /// <summary>
    /// 選択画面から戻る時の処理
    /// </summary>
    public event Action OnCharacterSelectionFinished;

    private void Start()
    {
        Initialize();
        GenerationFormationModel();
        GenerationFormationSlotUI();
        _formationCharacterListDisplay.GenerationCharacterIconListUI(this);
        // 初期編成を追加
        CombatInformationManager.Instance.AddCombatInfoCharacter(GetCurrentFormationData());
    }

    /// <summary>
    /// 初期化
    /// </summary>
    private void Initialize()
    {
        _formationSlotDragController.OnFormationSlotSwapRequested += SwapFormation;
    }

    /// <summary>
    /// 現在の編成キャラクターを取得
    /// </summary>
    /// <returns>現在の編成データ</returns>
    private List<CharacterBaseData> GetCurrentFormationData()
    {
        var data = new List<CharacterBaseData>();
        foreach (var d in _currentFormationData)
        {
            if(d.FormationSlotState != FormationSlotState.Assigned) continue;
            
            data.Add(d.CharacterTitleData.CharacterBaseData);
        }

        return data;
    }
    
    /// <summary>
    /// 編成枠が選択されたとき
    /// </summary>
    private void OnFormationSlotSelected(int selectIndex)
    {
        var data = _currentFormationData[selectIndex];
        if(data.FormationSlotState == FormationSlotState.Locked) return;
        
        _formationCharacterListDisplay.DisplaySwitch(true);
        _formationButtonUI.SetActive(false);
        _currentSelectIndex = selectIndex;
        
        // 選択画面に現在の編成キャラクターを表示
        _selectedCharacterModelDisplay.DisplaySelectCharacterModel(data.CharacterTitleData);
        _formationCharacterModelDisplay.DisplaySwitch(false);
        _selectedCharacterModelDisplay.DisplaySwitch(true);
        
        OnCharacterSelectionStarted?.Invoke();
    }
    
    /// <summary>
    /// 選択画面のモデルを変更する
    /// </summary>
    /// <param name="selectedCharacterTitleData">選択したキャラクター</param>
    public void OnCharacterSelected(CharacterTitleData selectedCharacterTitleData)
    {
        // 選択画面のプレビューモデルだけを変更
        _selectedCharacterModelDisplay.DisplaySelectCharacterModel(selectedCharacterTitleData);
    }

    /// <summary>
    /// キャラクター選択を終了する
    /// </summary>
    /// <param name="flag">true：編成を更新する　false：編成を更新しない</param>
    public void ConfirmCharacterSelection(bool flag)
    {
        if (_currentSelectIndex < 0) return;
        
        // 編成の更新を行う
        if(flag) UpdateFormationCharacterData();
        ReturnFormationDisplay();
        _currentSelectIndex = -1;
        
        // 現在の編成を保存する
        CombatInformationManager.Instance.AddCombatInfoCharacter(GetCurrentFormationData());
        OnCharacterSelectionFinished?.Invoke();
    }

    /// <summary>
    /// 編成画面の表示切り替え
    /// </summary>
    /// <param name="flag">true：表示　false：非表示</param>
    public void DisplayFormation(bool flag)
    {
        _formationButtonUI.SetActive(flag);
        _formationCharacterModelDisplay.DisplaySwitch(flag);
        
        if (flag) TitleCameraAngleControl.Instance.RegisterCameraEvent(UpdateFormationSlotButtonPosition);
        else TitleCameraAngleControl.Instance.UnregisterCameraEvent(UpdateFormationSlotButtonPosition);
    }

    /// <summary>
    /// 編成キャラクターのデータを更新する
    /// </summary>
    private void UpdateFormationCharacterData()
    {
        var selectedData = _selectedCharacterModelDisplay.CurrentSelectModel;
        if(selectedData == null) return;
        
        _currentFormationData[_currentSelectIndex].SetCharacterTitleData(selectedData);
        _formationSlotButtons[_currentSelectIndex].SetCharacterTitleData(selectedData);
        _formationCharacterModelDisplay.DisplayFormationCharacterModel(selectedData, _currentSelectIndex);
    }
    
    /// <summary>
    /// 編成画面に戻る際に行う処理
    /// </summary>
    private void ReturnFormationDisplay()
    {
        // 選択画面を非表示にし、編成画面に戻す
        _formationCharacterListDisplay.DisplaySwitch(false);
        _formationButtonUI.SetActive(true);
        _formationCharacterModelDisplay.DisplaySwitch(true);
        _selectedCharacterModelDisplay.DisplaySwitch(false);
    }

    /// <summary>
    /// 編成枠のキャラクターを入れ替える
    /// ・入れ替えが行われたことによる変更を行う
    /// </summary>
    /// <param name="dragIndex">ドラッグした編成枠のインデックス</param>
    /// <param name="dropIndex">ドロップした編成枠のインデックス</param>
    private void SwapFormation(int dragIndex, int dropIndex)
    {
        if(dragIndex == dropIndex) return;
        var dragData = _currentFormationData[dragIndex];
        var dropData = _currentFormationData[dropIndex];
        
        if(dragData.FormationSlotState == FormationSlotState.Locked || dropData.FormationSlotState == FormationSlotState.Locked) return;
        // 編成データの入れ替え
        _currentFormationData[dragIndex] = dropData;
        _currentFormationData[dropIndex] = dragData;
        
        UpdateFormationSlot(dragIndex);
        UpdateFormationSlot(dropIndex);
    }

    /// <summary>
    /// モデルの生成
    /// </summary>
    private void GenerationFormationModel()
    {
        // モデルを生成
        for (int i = 0; i < _currentFormationData.Count; i++)
        {
            var data = _currentFormationData[i];
            var characterData = data.FormationSlotState == FormationSlotState.Assigned ? data.CharacterTitleData : null;
            _formationCharacterModelDisplay.DisplayFormationCharacterModel(characterData, i);
        }
    }
    
    /// <summary>
    /// UIの生成
    /// </summary>
    private void GenerationFormationSlotUI()
    {
        var count = _formationCharacterModelDisplay.GenerateFormationPositions.Length;
        _formationSlotButtons = new FormationSlotButton[count];
        // UIを生成して、データの設定を行う
        for (int i = 0; i < count; i++)
        {
            // 表示位置を取得
            var worldPos = _formationCharacterModelDisplay.GenerateFormationPositions[i].position;
            var screenPos = UIPositionConverter.WorldToScreenPosition(worldPos + _uiOffset, _mainCamera);
            var localPos = UIPositionConverter.ScreenToCanvasLocalPosition(screenPos, _canvas);
            
            SetUpFormationsSlot(i, localPos);
        }
    }
    
    /// <summary>
    /// 編成スロットの設定
    /// </summary>
    private void SetUpFormationsSlot(int index, Vector2 pos)
    {
        var data = _currentFormationData[index];
        var obj = Instantiate(_formationSlotButtonPrefab, _formationButtonUI.transform);
        obj.transform.position = pos;
        
        // 編成スロットの設定
        var slotButton = obj.GetComponent<FormationSlotButton>();
        slotButton.Initialize(data.CharacterTitleData, index);
        _formationSlotButtons[index] = slotButton;
        ActionRegister(slotButton);
    }

    /// <summary>
    /// 編成スロットUIの位置を更新する
    /// </summary>
    private void UpdateFormationSlotButtonPosition(CinemachineBrain brain)
    {
        for (int i = 0; i < _formationSlotButtons.Length; i++)
        {
            var worldPos = _formationCharacterModelDisplay.GenerateFormationPositions[i].position;
            var screenPos = UIPositionConverter.WorldToScreenPosition(worldPos + _uiOffset, _mainCamera);
            var localPos = UIPositionConverter.ScreenToCanvasLocalPosition(screenPos, _canvas);
            _formationSlotButtons[i].transform.localPosition = localPos;
        }
    }

    /// <summary>
    /// 編成スロットの更新
    /// </summary>
    /// <param name="index">更新を行う編成スロット</param>
    private void UpdateFormationSlot(int index)
    {
        var data = _currentFormationData[index];
        var characterData = data.FormationSlotState == FormationSlotState.Assigned ? data.CharacterTitleData : null;
        
        // スロット更新
        _formationSlotButtons[index].SetCharacterTitleData(characterData);
        // 3Dモデル更新
        _formationCharacterModelDisplay.DisplayFormationCharacterModel(characterData, index);
    }

    private void ActionRegister(FormationSlotButton slotButton)
    {
        // 編成枠の選択
        slotButton.OnSlotSelected += OnFormationSlotSelected;
        // 編成枠のドラッグ&ドロップ
        var dc = _formationSlotDragController;
        slotButton.OnSlotDragging += dc.Dragging;
        slotButton.OnSlotSwapBegin += dc.BeginDrag;
        slotButton.OnSlotSwapEnd += dc.EndDrag;
        slotButton.OnSlotDrop += dc.Drop;
    }
}
