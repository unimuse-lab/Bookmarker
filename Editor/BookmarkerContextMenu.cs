#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace UniMuseLab.Bookmarker
{
    public class BookmarkerContextMenu
    {
        private const int MenuPriority = 100;

        // Projectビュー（左側ツリー・右側エリア共通）
        [MenuItem("Assets/UniMuse.lab/Bookmarker に追加", false, MenuPriority)]
        public static void AddFromProject()
        {
            // Selection.objects が空の場合のバックアップとして、現在のアセット選択を強制取得
            Object[] selected = Selection.GetFiltered<Object>(SelectionMode.Assets);

            if (selected == null || selected.Length == 0) return;

            var tasks = new List<(string path, string name)>();
            foreach (Object obj in selected)
            {
                string path = AssetDatabase.GetAssetPath(obj);
                if (!string.IsNullOrEmpty(path) && path != "Assets")
                {
                    tasks.Add((path, obj.name));
                }
            }

            foreach (var task in tasks)
            {
                BookmarkerWindow.AddAssetEntry(task.path, "", task.name, false);
            }
        }

        // Hierarchy用
        [MenuItem("GameObject/UniMuse.lab/Bookmarker に追加", false, MenuPriority)]
        public static void AddFromHierarchy(MenuCommand menuCommand)
        {
            // menuCommand.context を使うことで、右クリックした対象を直接特定
            Object targetObj = menuCommand.context ?? Selection.activeObject;
            if (targetObj == null) return;

            // 複数選択にも対応させるため、基本は Selection を使いつつ targetObj を保険にする
            Object[] selected = Selection.gameObjects.Length > 0 ? Selection.objects : new Object[] { targetObj };

            var tasks = new List<(string path, string rel, string name, bool isH)>();
            foreach (Object obj in selected)
            {
                string path = BookmarkerWindow.GetAssetPathForObject(obj, out string rel, out bool isH);
                if (!string.IsNullOrEmpty(path))
                {
                    tasks.Add((path, rel, obj.name, isH));
                }
            }

            foreach (var task in tasks)
            {
                BookmarkerWindow.AddAssetEntry(task.path, task.rel, task.name, task.isH);
            }
        }
    }
}
#endif