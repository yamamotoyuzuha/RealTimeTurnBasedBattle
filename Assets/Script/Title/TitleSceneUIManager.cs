using System;
using UnityEngine;

/// <summary>
/// タイトル画面のUIを管理する
/// </summary>
public class TitleSceneUIManager : MonoBehaviour
{
    [SerializeField] private CharacterFormationDisplay _characterFormationDisplay;
    [Header("タイトルのUI"), SerializeField] private GameObject _titleUIObj;
    [Header("編成画面のUI"), SerializeField] private GameObject _formationUIObj;
    [Header("キャラクター編成画面のUI"), SerializeField] private GameObject _characterSelectUIObj;

    /// <summary>
    /// 現在のタイトル画面の遷移状態
    /// </summary>
    private TitleSceneState _currentTitleSceneState;

    private void Start()
    {
        _characterFormationDisplay.DisplayFormation(false);
        _currentTitleSceneState = TitleSceneState.Home;
        TitleCameraAngleControl.Instance.ChangeCameraAngle(_currentTitleSceneState);
    }

    private void OnEnable()
    {
        _characterFormationDisplay.OnCharacterSelectionStarted += NextDisplay;
        _characterFormationDisplay.OnCharacterSelectionFinished += BackDisplay;
    }

    private void OnDisable()
    {
        _characterFormationDisplay.OnCharacterSelectionStarted -= NextDisplay;
        _characterFormationDisplay.OnCharacterSelectionFinished -= BackDisplay;
    }

    /// <summary>
    /// タイトル画面のステートを切り替える
    /// </summary>
    /// <param name="nextState">切り替え後のステート</param>
    private void ChangeTitleSceneState(TitleSceneState nextState)
    {
        _currentTitleSceneState = nextState;
        UpdateTitleSceneUI();
        TitleCameraAngleControl.Instance.ChangeCameraAngle(_currentTitleSceneState);
    }

    /// <summary>
    /// タイトル画面のUIを更新
    /// </summary>
    private void UpdateTitleSceneUI()
    {
        switch (_currentTitleSceneState)
        {
            case TitleSceneState.Home:
                _titleUIObj.SetActive(true);
                _formationUIObj.SetActive(false);
                _characterSelectUIObj.SetActive(false);
                break;

            case TitleSceneState.Formation:
                _titleUIObj.SetActive(false);
                _formationUIObj.SetActive(true);
                _characterSelectUIObj.SetActive(false);
                break;
            
            case TitleSceneState.Selection:
                _titleUIObj.SetActive(false);
                _formationUIObj.SetActive(false);
                _characterSelectUIObj.SetActive(true);
                break;
        }
    }

    /// <summary>
    /// 次の画面に向う
    /// </summary>
    public void NextDisplay()
    {
        switch (_currentTitleSceneState)
        {
            case TitleSceneState.Home:
                ChangeTitleSceneState(TitleSceneState.Formation);
                _characterFormationDisplay.DisplayFormation(true);
                break;
            
            case TitleSceneState.Formation:
                ChangeTitleSceneState(TitleSceneState.Selection);
                _characterFormationDisplay.DisplayFormation(false);
                break;
        }
    }

    /// <summary>
    /// 前の画面に戻る
    /// </summary>
    public void BackDisplay()
    {
        switch (_currentTitleSceneState)
        {
            case TitleSceneState.Formation:
                ChangeTitleSceneState(TitleSceneState.Home);
                _characterFormationDisplay.DisplayFormation(false);
                break;
            
            case TitleSceneState.Selection:
                ChangeTitleSceneState(TitleSceneState.Formation);
                _characterFormationDisplay.DisplayFormation(true);
                break;
        }
    }
}
