using System;
using UnityEngine;

/// <summary>
/// 編成スロットデータ
/// </summary>
[Serializable]
public class FormationSlotData
{
    [SerializeField] private CharacterTitleData _characterTitleData;
    [SerializeField] private bool _isLocked;

    public CharacterTitleData CharacterTitleData => _characterTitleData;

    public FormationSlotState FormationSlotState
    {
        get
        {
            if (_isLocked) return FormationSlotState.Locked;

            return CharacterTitleData == null ? FormationSlotState.Empty : FormationSlotState.Assigned;
        }
    }

    /// <summary>
    /// 編成キャラクターを設定
    /// </summary>
    /// <param name="characterTitleData">設定後のキャラクター</param>
    public void SetCharacterTitleData(CharacterTitleData characterTitleData)
    {
        if(_isLocked) return;
        
        _characterTitleData = characterTitleData;
    }
}

/// <summary>
/// 編成スロットの状態
/// </summary>
public enum FormationSlotState
{
    Empty,
    Assigned,
    Locked
}
