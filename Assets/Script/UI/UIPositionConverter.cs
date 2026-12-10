using UnityEngine;

/// <summary>
/// UIの座標変換を管理
/// </summary>
public static class UIPositionConverter
{
    /// <summary>
    /// ワールド座標をスクリーン座標に変換
    /// </summary>
    /// <param name="worldPos">変換するワールド座標</param>
    /// <param name="mainCamera">メインカメラ</param>
    /// <returns>スクリーン座標</returns>
    public static Vector2 WorldToScreenPosition(Vector3 worldPos, Camera mainCamera)
    {
        return RectTransformUtility.WorldToScreenPoint(mainCamera, worldPos);
    }

    /// <summary>
    /// スクリーン座標をCanvasのローカル座標に変換
    /// </summary>
    /// <param name="screenPos">変換するスクリーン座標</param>
    /// <param name="canvas">変換先のCanvas</param>
    /// <returns>Canvasのローカル座標</returns>
    public static Vector2 ScreenToCanvasLocalPosition(Vector2 screenPos, Canvas canvas)
    {
        return canvas.transform.InverseTransformPoint(screenPos);
    }
}
