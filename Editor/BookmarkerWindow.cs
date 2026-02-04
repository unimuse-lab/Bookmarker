#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Collections.Generic;
using Object = UnityEngine.Object;
using UnityEngine.SceneManagement;
using System.IO; // ディレクトリ操作のために追加

namespace UniMuseLab.Bookmarker
{
    public class BookmarkerWindow : EditorWindow
    {
        public BookmarkerData data;
        private Vector2 _scrollPosition;

        // 保存先パスの定義（ここだけ変更：パッケージ内ではなくAssetsフォルダに保存するため）
        private const string SAVE_ROOT = "Assets/UniMuseData";
        private const string SAVE_FOLDER = "Bookmarker";
        private const string DATA_FILE_NAME = "BookmarkerData.asset";

        [MenuItem("UniMuse.lab/Bookmarker")]
        public static void ShowWindow()
        {
            var window = GetWindow<BookmarkerWindow>();
            window.titleContent = new GUIContent(Localization.Get("WindowTitle"));
        }

        private void OnEnable() => data = LoadOrCreateData();

        // 【修正箇所】スクリプトの場所ではなく、固定のデータ保存パスを返すように変更
        private string GetDataPath()
        {
            // Assets/UniMuseData/Bookmarker/BookmarkerData.asset を返す
            return Path.Combine(SAVE_ROOT, SAVE_FOLDER, DATA_FILE_NAME).Replace("\\", "/");
        }

        public BookmarkerData LoadOrCreateData()
        {
            string path = GetDataPath();
            var loadedData = AssetDatabase.LoadAssetAtPath<BookmarkerData>(path);
            
            if (loadedData == null)
            {
                // 【修正箇所】フォルダが存在しない場合のみ作成する処理に変更
                if (!AssetDatabase.IsValidFolder(SAVE_ROOT))
                {
                    AssetDatabase.CreateFolder("Assets", "UniMuseData");
                }
                string fullFolderPath = Path.Combine(SAVE_ROOT, SAVE_FOLDER).Replace("\\", "/");
                if (!AssetDatabase.IsValidFolder(fullFolderPath))
                {
                    AssetDatabase.CreateFolder(SAVE_ROOT, SAVE_FOLDER);
                }

                loadedData = ScriptableObject.CreateInstance<BookmarkerData>();
                AssetDatabase.CreateAsset(loadedData, path);
                AssetDatabase.SaveAssets();
            }
            return loadedData;
        }

        private void OnGUI()
        {
            HandleDragAndDrop(new Rect(0, 0, position.width, position.height));
            Localization.DrawLanguageHeader(this);

            if (data == null) { OnEnable(); return; }

            DrawBulkDeleteButton();
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField(Localization.Get("ListHeader"), EditorStyles.boldLabel);

            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);
            DrawAssetList();
            EditorGUILayout.EndScrollView();

            if (GUI.changed) { EditorUtility.SetDirty(data); AssetDatabase.SaveAssets(); }
        }

        private void HandleDragAndDrop(Rect dropArea)
        {
            Event currentEvent = Event.current;
            if (currentEvent.type == EventType.DragUpdated || currentEvent.type == EventType.DragPerform)
            {
                DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
                if (currentEvent.type == EventType.DragPerform)
                {
                    DragAndDrop.AcceptDrag();
                    foreach (Object obj in DragAndDrop.objectReferences)
                    {
                        string path = GetAssetPathForObject(obj, out string rel, out bool isH);
                        if (!string.IsNullOrEmpty(path)) AddAssetEntry(path, rel, obj.name, isH);
                    }
                    currentEvent.Use();
                }
            }
        }

        public static string GetAssetPathForObject(Object obj, out string relativePath, out bool isHierarchyActual)
        {
            relativePath = "";
            isHierarchyActual = false;
            string assetPath = AssetDatabase.GetAssetPath(obj);

            if (string.IsNullOrEmpty(assetPath))
            {
                if (obj is GameObject go)
                {
                    isHierarchyActual = true;
                    Object source = PrefabUtility.GetCorrespondingObjectFromSource(go);
                    if (source != null)
                    {
                        GameObject rootInstance = PrefabUtility.GetOutermostPrefabInstanceRoot(go);
                        Object prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(rootInstance);
                        if (prefabAsset != null)
                        {
                            assetPath = AssetDatabase.GetAssetPath(prefabAsset);
                            relativePath = (rootInstance == go) ? "/" : GetRelativePath(go.transform, rootInstance.transform);
                        }
                    }
                }
            }
            return assetPath;
        }

        private static string GetRelativePath(Transform target, Transform root)
        {
            if (target == root) return "/";
            string path = target.name;
            Transform current = target.parent;
            while (current != null && current != root) { path = current.name + "/" + path; current = current.parent; }
            return path;
        }

        private string GetInstanceDisplayPath(AssetEntry entry)
        {
            Object asset = AssetDatabase.LoadMainAssetAtPath(entry.Path);
            for (int j = 0; j < SceneManager.sceneCount; j++)
            {
                Scene scene = SceneManager.GetSceneAt(j);
                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                    {
                        if (PrefabUtility.GetCorrespondingObjectFromSource(child.gameObject) == asset)
                        {
                            GameObject rootInstance = PrefabUtility.GetOutermostPrefabInstanceRoot(child.gameObject);
                            string hPath = $"Hierarchy/{scene.name}/{rootInstance.name}";
                            if (entry.RelativePath != "/" && !string.IsNullOrEmpty(entry.RelativePath)) hPath += "/" + entry.RelativePath;
                            return hPath.Replace("//", "/");
                        }
                    }
                }
            }
            return $"Hierarchy/[Not Found]/{System.IO.Path.GetFileNameWithoutExtension(entry.Path)}";
        }

        private void DrawBulkDeleteButton()
        {
            GUI.enabled = data.Entries.Count > 0;
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            if (GUILayout.Button(Localization.Get("BulkDeleteButton"), GUILayout.Width(150)))
                if (EditorUtility.DisplayDialog(Localization.Get("BulkDeleteConfirmTitle"), Localization.Get("BulkDeleteConfirmMsg"), "Yes", "No"))
                { data.Entries.Clear(); GUI.changed = true; }
            EditorGUILayout.EndHorizontal();
            GUI.enabled = true;
        }

        private void DrawAssetList()
        {
            List<int> indicesToRemove = new List<int>();
            GUIStyle removeButtonStyle = new GUIStyle(EditorStyles.label) { normal = { textColor = Color.red }, hover = { textColor = Color.white }, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            GUIStyle pathStyle = new GUIStyle(EditorStyles.miniLabel) { normal = { textColor = Color.gray } };

            for (int i = 0; i < data.Entries.Count; i++)
            {
                AssetEntry entry = data.Entries[i];
                Object asset = AssetDatabase.LoadMainAssetAtPath(entry.Path);

                EditorGUILayout.BeginVertical(GUI.skin.box);
                EditorGUILayout.BeginHorizontal();
                var icon = asset != null ? AssetDatabase.GetCachedIcon(entry.Path) : EditorGUIUtility.IconContent("console.erroricon").image;
                GUILayout.Label(new GUIContent(icon), GUILayout.Width(20), GUILayout.Height(16));
                entry.Name = EditorGUILayout.TextField(entry.Name);
                GUILayout.FlexibleSpace();

                if (GUILayout.Button(Localization.Get("JumpButton"), GUILayout.Width(60)) && asset != null)
                {
                    JumpToAsset(entry);
                    GUIUtility.ExitGUI();
                }

                if (GUILayout.Button("×", removeButtonStyle, GUILayout.Width(25), GUILayout.Height(15))) indicesToRemove.Add(i);
                EditorGUILayout.EndHorizontal();

                string displayPath = string.IsNullOrEmpty(entry.RelativePath) ? entry.Path : GetInstanceDisplayPath(entry);
                EditorGUILayout.LabelField(displayPath, pathStyle);
                EditorGUILayout.EndVertical();
            }
            foreach (int index in indicesToRemove.OrderByDescending(x => x)) data.Entries.RemoveAt(index);
        }

        public static void AddAssetEntry(string assetPath, string relativePath, string nameSuggestion, bool isHierarchy)
        {
            var window = GetWindow<BookmarkerWindow>(Localization.Get("WindowTitle"), false);
            if (window.data == null) window.data = window.LoadOrCreateData();

            string finalRelPath = isHierarchy ? relativePath : "";
            if (!window.data.Entries.Any(e => e.Path == assetPath && e.RelativePath == finalRelPath))
            {
                window.data.Entries.Add(new AssetEntry { Path = assetPath, RelativePath = finalRelPath, Name = nameSuggestion });
                EditorUtility.SetDirty(window.data);
                AssetDatabase.SaveAssets();
                window.Repaint();
            }
        }

        private void JumpToAsset(AssetEntry entry)
        {
            Object asset = AssetDatabase.LoadMainAssetAtPath(entry.Path);
            if (asset == null) return;
            bool jumped = false;
            if (!string.IsNullOrEmpty(entry.RelativePath))
            {
                for (int j = 0; j < SceneManager.sceneCount; j++)
                {
                    Scene scene = SceneManager.GetSceneAt(j);
                    foreach (GameObject root in scene.GetRootGameObjects())
                    {
                        foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                        {
                            if (PrefabUtility.GetCorrespondingObjectFromSource(child.gameObject) == asset)
                            {
                                GameObject target = child.gameObject;
                                if (entry.RelativePath != "/" && !string.IsNullOrEmpty(entry.RelativePath))
                                {
                                    GameObject rootInstance = PrefabUtility.GetOutermostPrefabInstanceRoot(child.gameObject);
                                    Transform t = rootInstance.transform.Find(entry.RelativePath);
                                    if (t != null) target = t.gameObject;
                                }
                                Selection.activeObject = target;
                                EditorGUIUtility.PingObject(target);
                                jumped = true; break;
                            }
                        }
                        if (jumped) break;
                    }
                    if (jumped) break;
                }
            }
            if (!jumped) { Selection.activeObject = asset; EditorGUIUtility.PingObject(asset); }
        }
    }
}
#endif