using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// キャラクターモデルの生成・取得・保持を管理
/// </summary>
public class CharacterModelManager : MonoBehaviour
{
    /// <summary>
    /// 生成済みのモデルを管理
    /// </summary>
    //private readonly Dictionary<Transform, Dictionary<CharacterTitleData, GameObject>> _models = new();
    private readonly Dictionary<Transform, Dictionary<CharacterTitleData, TitleCharacterModelData>> _models = new();

    public GameObject GetOrCreateCharacterModel(CharacterTitleData characterTitleData, Transform parent)
    {
        // 表示場所の辞書を取得
        if (!_models.TryGetValue(parent, out var models))
        {
            models = new Dictionary<CharacterTitleData, TitleCharacterModelData>();
            _models.Add(parent, models);
        }

        // すでに生成されている場合は再利用
        if (models.TryGetValue(characterTitleData, out var model))
        {
            if (model != null) return model.CharacterModel;

            models.Remove(characterTitleData);
        }

        // まだ生成されていない場合は生成
        var m = Instantiate(characterTitleData.CharacterPrefab, parent);
        m.transform.localPosition = Vector3.zero;
        m.transform.localRotation = Quaternion.identity;
        m.SetActive(false);
        // キャラクターのモデルデータを作成
        var mData = new TitleCharacterModelData(m);
        models.Add(characterTitleData, mData);

        return m;
    }
    
    public GameObject GetCharacterModel(CharacterTitleData characterTitleData, Transform parent)
    {
        if(characterTitleData == null || parent == null) return null;
        
        if (_models.TryGetValue(parent, out var models) 
            && models.TryGetValue(characterTitleData, out var model)) return model.CharacterModel;

        return null;
    }
    
    public OutGameAnimation GetCharacterAnimation(CharacterTitleData characterTitleData, Transform parent)
    {
        if(characterTitleData == null || parent == null) return null;
        
        if (_models.TryGetValue(parent, out var models) 
            && models.TryGetValue(characterTitleData, out var model)) return model.Animation;
        
        return null;
    }
}
