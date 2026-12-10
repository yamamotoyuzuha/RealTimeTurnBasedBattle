using Cinemachine;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// タイトル画面のカメラアングル制御
/// </summary>
public class TitleCameraAngleControl : MonoBehaviour
{
    public static TitleCameraAngleControl Instance { get; private set; }

    [Header("ホームカメラ"), SerializeField] private CinemachineVirtualCamera _homeVirtualCamera;
    [Header("編成画面カメラ"), SerializeField] private CinemachineVirtualCamera _formationVirtualCamera;
    [Header("選択画面カメラ"),  SerializeField] private CinemachineVirtualCamera _selectionVirtualCamera;
    private const int Priority = 10; // カメラの優先度
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void RegisterCameraEvent(UnityAction<CinemachineBrain> action)
    {
        CinemachineCore.CameraUpdatedEvent.AddListener(action);
    }

    public void UnregisterCameraEvent(UnityAction<CinemachineBrain> action)
    {
        CinemachineCore.CameraUpdatedEvent.RemoveListener(action);
    }

    /// <summary>
    /// カメラアングルの切り替え
    /// </summary>
    /// <param name="state">変更後のカメラアングル</param>
    public void ChangeCameraAngle(TitleSceneState state)
    {
        CameraPriorityReset();

        switch (state)
        {
            case TitleSceneState.Home:
                _homeVirtualCamera.Priority = Priority;
                break;
            
            case TitleSceneState.Formation:
                _formationVirtualCamera.Priority = Priority;
                break;
            
            case TitleSceneState.Selection:
                _selectionVirtualCamera.Priority = Priority;
                break;
        }
    }

    private void CameraPriorityReset()
    {
        _homeVirtualCamera.Priority = 0;
        _formationVirtualCamera.Priority = 0;
        _selectionVirtualCamera.Priority = 0;
    }
}
