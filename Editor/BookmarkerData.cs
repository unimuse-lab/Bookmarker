#if UNITY_EDITOR

using UnityEngine;
using System.Collections.Generic;

namespace UniMuseLab.Bookmarker 
{
    // リストに保持する個々のエントリのデータ構造
    [System.Serializable]
    public class AssetEntry
    {
        // ユーザーが設定する任意の名称
        public string Name = "New Asset";
        
        // アセットのプロジェクト内パス (例: "Assets/Materials/MyMat.mat")
        public string Path; 
        
        // プレハブ内の要素への相対パス (GameObjectアセットの場合にのみ使用)
        public string RelativePath = ""; 
    }

    // 全体のデータを永続化するためのScriptableObject
    [CreateAssetMenu(fileName = "BookmarkerData", menuName = "UniMuse.lab/Bookmarker Data")] 
    public class BookmarkerData : ScriptableObject
    {
        public List<AssetEntry> Entries = new List<AssetEntry>();
        // public Language SavedLanguage = Language.JP; 
    }
}
#endif