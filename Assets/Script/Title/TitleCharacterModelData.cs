using UnityEngine;

/// <summary>
/// タイトル画面で使用するキャラクターモデルと関連コンポーネントを管理
/// </summary>
public class TitleCharacterModelData
{
    /// <summary>
    /// キャラクターモデル
    /// </summary>
    public GameObject CharacterModel { get; private set; }
    /// <summary>
    /// アウトゲーム用のアニメーション
    /// </summary>
    public OutGameAnimation Animation { get; private set; }

    public TitleCharacterModelData(GameObject obj)
    {
        CharacterModel = obj;
        Animation = obj.GetComponent<OutGameAnimation>();
    }
}
