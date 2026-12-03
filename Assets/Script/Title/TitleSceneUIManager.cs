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

    /// <summary>
    /// タイトル画面の表示切り替え
    /// </summary>
    public void ToggleDisplay()
    {
        switch (_currentTitleSceneState)
        {
            case TitleSceneState.Home:
                _titleUIObj.SetActive(false);
                _characterSelectUIObj.SetActive(true);
                _characterFormationDisplay.DisplayFormation(true);
                _currentTitleSceneState = TitleSceneState.Formation;
                TitleCameraAngleControl.Instance.ChangeCameraAngle(_currentTitleSceneState);
                break;
            
            case TitleSceneState.Formation:
                _titleUIObj.SetActive(true);
                _characterSelectUIObj.SetActive(false);
                _characterFormationDisplay.DisplayFormation(false);
                _currentTitleSceneState = TitleSceneState.Home;
                TitleCameraAngleControl.Instance.ChangeCameraAngle(_currentTitleSceneState);
                break;
        }
    }
}
