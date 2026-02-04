#if UNITY_EDITOR

using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace UniMuseLab.Bookmarker 
{
    public enum Language { JP, EN, KR }

    public static class Localization
    {
        public static Language CurrentLanguage = Language.JP;

        private static readonly Dictionary<string, Dictionary<Language, string>> Table =
            new Dictionary<string, Dictionary<Language, string>>()
        {
            // --- ウィンドウタイトル / メニュー名 ---
            { "WindowTitle", new Dictionary<Language, string> { { Language.JP, "Bookmarker" }, { Language.EN, "Bookmarker" }, { Language.KR, "Bookmarker" } } },
            { "MenuItem", new Dictionary<Language, string> { { Language.JP, "Bookmarker" }, { Language.EN, "Bookmarker" }, { Language.KR, "북마커" } } },
            
            // --- UIテキスト ---
            { "DataNotFound", new Dictionary<Language, string> 
                { 
                    { Language.JP, "データが見つかりません。OnEnableを再実行します。" }, 
                    { Language.EN, "Data not found. Retrying OnEnable." }, 
                    { Language.KR, "데이터를 찾을 수 없습니다. OnEnable을 다시 시도합니다。" } 
                } 
            },
            { "BulkDeleteButton", new Dictionary<Language, string> 
                { 
                    { Language.JP, "全ての登録を削除" }, 
                    { Language.EN, "Delete All Entries" }, 
                    { Language.KR, "모든 등록 삭제" } 
                } 
            },
            { "BulkDeleteConfirmTitle", new Dictionary<Language, string> 
                { 
                    { Language.JP, "全登録の削除確認" }, 
                    { Language.EN, "Confirm Deleting All Entries" }, 
                    { Language.KR, "모든 등록 삭제 확인" } 
                } 
            },
            { "BulkDeleteConfirmMsg", new Dictionary<Language, string> 
                { 
                    { Language.JP, "登録されているアセットパスをすべて削除してもよろしいですか？\nこの操作は元に戻せません。" }, 
                    { Language.EN, "Are you sure you want to delete all registered asset paths?\nThis operation cannot be undone." }, 
                    { Language.KR, "등록된 모든 에셋 경로를 삭제하시겠습니까?\n이 작업은 되돌릴 수 없습니다。" } 
                } 
            },
            { "ConfirmYes", new Dictionary<Language, string> { { Language.JP, "はい" }, { Language.EN, "Yes" }, { Language.KR, "예" } } },
            { "ConfirmCancel", new Dictionary<Language, string> { { Language.JP, "キャンセル" }, { Language.EN, "Cancel" }, { Language.KR, "취소" } } },
            { "ListHeader", new Dictionary<Language, string> 
                { 
                    { Language.JP, "ブックマークリスト" }, 
                    { Language.EN, "Bookmark List" }, 
                    { Language.KR, "북마크 목록" } 
                } 
            },
            { "DragDropArea", new Dictionary<Language, string> 
                { 
                    { Language.JP, "マテリアル、テクスチャ、フォルダなどをドロップして追加" }, 
                    { Language.EN, "Drop materials, textures, or folders here to add" }, 
                    { Language.KR, "재료、텍스처、폴더 등을 드롭하여 추가" } 
                } 
            },
            { "JumpButton", new Dictionary<Language, string> { { Language.JP, "ジャンプ" }, { Language.EN, "Jump" }, { Language.KR, "이동" } } },
            { "JumpButtonTooltip", new Dictionary<Language, string> 
                { 
                    { Language.JP, "Projectウィンドウでアセットを選択しハイライト表示します" }, 
                    { Language.EN, "Selects and highlights the asset in the Project window" }, 
                    { Language.KR, "Project 창에서 에셋을 선택하고 강조 표시합니다" } 
                } 
            },
            { "AssetNotFoundTitle", new Dictionary<Language, string> { { Language.JP, "アセットが見つかりません" }, { Language.EN, "Asset Not Found" }, { Language.KR, "에셋을 찾을 수 없습니다" } } },
            { "AssetNotFoundMsg", new Dictionary<Language, string> 
                { 
                    { Language.JP, "パス: {0} に対応するアセットが存在しません。リストから削除してください。" }, 
                    { Language.EN, "Asset corresponding to path: {0} does not exist. Please remove it from the list." }, 
                    { Language.KR, "경로: {0} 에 해당하는 에셋이 존재하지 않습니다. 목록에서 삭제해주세요。" } 
                } 
            },
            { "AddContextMenu", new Dictionary<Language, string> { { Language.JP, "Bookmarker に追加" }, { Language.EN, "Add to Bookmarker" }, { Language.KR, "Bookmarker에 추가" } } },
            { "AddContextMenuMsg", new Dictionary<Language, string> { { Language.JP, "追加する有効なアセットが選択されていません。" }, { Language.EN, "No valid assets are selected for addition." }, { Language.KR, "추가할 유효한 에셋이 선택되지 않았습니다。" } } },

            // --- 翻訳機免責事項 ---
            { "Disclaimer", new Dictionary<Language, string> { { Language.EN, "Translated by machine" }, { Language.KR, "기계 번역됨" } } }
        };

        // 指定されたキーの翻訳テキストを取得するメソッド
        public static string Get(string key, params object[] args)
        {
            if (Table.ContainsKey(key) && Table[key].ContainsKey(CurrentLanguage))
            {
                string format = Table[key][CurrentLanguage];
                if (args.Length > 0)
                {
                    return string.Format(format, args);
                }
                return format;
            }
            return key;
        }

        // 言語選択UIの描画と、翻訳機による翻訳であることの明示
        public static void DrawLanguageHeader(BookmarkerWindow window)
        {
            EditorGUILayout.BeginHorizontal();
            {
                // 翻訳機表示のスタイルを定義 (小さく表示し、左揃え)
                GUIStyle disclaimerStyle = new GUIStyle(EditorStyles.label);
                disclaimerStyle.fontSize = 9;
                disclaimerStyle.alignment = TextAnchor.MiddleLeft; // 左揃え
                disclaimerStyle.normal.textColor = Color.gray;

                // 翻訳機による翻訳であることの明示
                if (CurrentLanguage == Language.EN || CurrentLanguage == Language.KR)
                {
                    // テキストを左寄せで表示
                    GUILayout.Label(Get("Disclaimer"), disclaimerStyle, GUILayout.Width(130));
                }

                // FlexibleSpaceで右側のUIを右に寄せる
                GUILayout.FlexibleSpace();

                // 言語選択ドロップダウン
                GUIContent[] langOptions = new GUIContent[]
                {
                    new GUIContent("日本語 (JP)"),
                    new GUIContent("English (EN)"),
                    new GUIContent("한국어 (KR)")
                };

                int selectedIndex = (int)CurrentLanguage;
                int newSelectedIndex = EditorGUILayout.Popup(selectedIndex, langOptions, GUILayout.Width(120));

                if (selectedIndex != newSelectedIndex)
                {
                    CurrentLanguage = (Language)newSelectedIndex;
                    window.Repaint();
                }
            }
            EditorGUILayout.EndHorizontal();
        }
    }
}
#endif