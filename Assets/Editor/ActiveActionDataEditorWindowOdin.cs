#if UNITY_EDITOR && ODIN_INSPECTOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Sirenix.OdinInspector.Editor;
using Sirenix.OdinInspector;
using Sirenix.Utilities.Editor;
using UnityEditor;
using UnityEngine;

namespace Quantum.Editor
{
    public class ActiveActionDataEditorWindowOdin : OdinMenuEditorWindow
    {
        private ActiveActionData _previouslySelectedActiveActionData;

        [MenuItem("My Game/Active Action Data Odin Editor")]
        private static void Open()
        {
            var window = GetWindow<ActiveActionDataEditorWindowOdin>();
            window.titleContent = new GUIContent("Active Action Data Editor");
            window.Show();
        }

        protected override void DrawMenu()
        {
            var currentlySelectedActiveActionData = MenuTree.Selection.FirstOrDefault()?.Value as ActiveActionData;
            if (currentlySelectedActiveActionData != _previouslySelectedActiveActionData)
            {
                // Close preview for previously selected ActiveActionData
                if (_previouslySelectedActiveActionData != null)
                {
                }
                _previouslySelectedActiveActionData = currentlySelectedActiveActionData;
            }
            base.DrawMenu();
        }

        protected override OdinMenuTree BuildMenuTree()
        {
            var tree = new OdinMenuTree(supportsMultiSelect: true)
            {
                Config = { DrawSearchToolbar = true, AutoFocusSearchBar = true }
            };

            var activeActionDataGroups = GetActiveActionDataGroups();

            foreach (var typeGroup in activeActionDataGroups)
            {
                foreach (var activeActionDataAsset in typeGroup.OrderBy(a => a.name))
                {
                    tree.Add($"{typeGroup.Key.Name}/{activeActionDataAsset.name}", activeActionDataAsset);
                }
            }

            return tree;
        }

        private IEnumerable<IGrouping<Type, ScriptableObject>> GetActiveActionDataGroups()
        {
            return AssetDatabase.FindAssets("t:ScriptableObject")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<ScriptableObject>)
                .Where(obj => obj is ActiveActionData && !obj.GetType().IsAbstract)
                .GroupBy(i => i.GetType())
                .OrderBy(g => g.Key.Name);
        }

        private void CreateAsset(Type type)
        {
            if (type == null || !typeof(ScriptableObject).IsAssignableFrom(type)) return;

            var instance = ScriptableObject.CreateInstance(type);
            var folder = GetSelectedFolder() ?? "Assets";
            var assetPath = AssetDatabase.GenerateUniqueAssetPath(Path.Combine(folder, $"New_{type.Name}.asset"));
            AssetDatabase.CreateAsset(instance, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            ForceMenuTreeRebuild();

            EditorGUIUtility.PingObject(instance);
            Selection.activeObject = instance;
        }

        /// <summary>
        /// Gets the folder path of the currently selected object in the Unity Editor.
        /// Returns the directory if the selected object is a folder, otherwise the parent directory.
        /// </summary>
        private string GetSelectedFolder()
        {
            var path = AssetDatabase.GetAssetPath(Selection.activeObject);
            return string.IsNullOrEmpty(path) ? null : Directory.Exists(path) ? path : Path.GetDirectoryName(path);
        }
    }
}
#endif