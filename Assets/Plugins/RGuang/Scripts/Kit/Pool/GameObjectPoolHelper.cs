#if UNITY_2019_3_OR_NEWER
using System;
using UnityEngine;
using UnityEngine.Events;
#if UNITY_EDITOR
using UnityEditor;
#endif
namespace RGuang.Kit
{
    /// <summary>
    /// 用于对象池中的对象
    /// 创建对象时，自动添加此组件
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameObjectPoolHelper : MonoBehaviour
    {
        [HideInInspector] public string PoolName;
        [HideInInspector] public long CreatedTime;
        [HideInInspector] public int UseCounter;
        [HideInInspector] public long LastSpawnTime;
        [HideInInspector] public long LastUnSpawnTime;
        [HideInInspector] public object UserData;
        public event UnityAction<GameObjectPoolHelper> E_OnDestroy;
        public event UnityAction<GameObjectPoolHelper> E_OnDisable;
        public event UnityAction<GameObjectPoolHelper> E_OnEnable;

        private void OnDisable() => E_OnDisable?.Invoke(this);
        private void OnEnable() => E_OnEnable?.Invoke(this);
        private void OnDestroy() => E_OnDestroy?.Invoke(this);


    }


    /**  -------------------     Editor     ---------------------  */

#if UNITY_EDITOR
    [CustomEditor(typeof(GameObjectPoolHelper))]
    internal sealed class GameObjectPoolInfoInspector : UnityEditor.Editor
    {
        private readonly GUIStyle style_defaultTxt = new GUIStyle();
        private readonly GUIStyle style_UseCounter = new GUIStyle();
        private readonly GUIStyle style_LastSpawnTime = new GUIStyle();
        private readonly GUIStyle style_lastUnSpawnTime = new GUIStyle();

        public override void OnInspectorGUI()
        {
            //base.OnInspectorGUI();
            serializedObject.Update();

            GameObjectPoolHelper t = (GameObjectPoolHelper)target;

            EditorGUI.BeginDisabledGroup(EditorApplication.isPlayingOrWillChangePlaymode);
            {
                EditorGUILayout.LabelField($"归属对象池: {t.PoolName}", style_defaultTxt);
                EditorGUILayout.LabelField($"创建时间: {new DateTime(t.CreatedTime)}", style_defaultTxt);
                EditorGUILayout.LabelField($"使用次数: {t.UseCounter}", style_UseCounter);
                EditorGUILayout.LabelField($"最新使用时间: {new DateTime(t.LastSpawnTime)}", style_LastSpawnTime);
                EditorGUILayout.LabelField($"最新回收时间: {new DateTime(t.LastUnSpawnTime)}", style_lastUnSpawnTime);

            }
            EditorGUI.EndDisabledGroup();

            serializedObject.ApplyModifiedProperties();
            //Repaint();
        }


        private void OnEnable()
        {
            /** -- Label -- */
            //style_createdCount.normal.textColor = new Color(0.80f, 0.30f, 0.30f);//Red
            //style_createdCount.normal.textColor = new Color(0.30f, 0.80f, 0.30f);//Green
            //style_createdCount.normal.textColor = new Color(0.30f, 0.30f, 0.80f);//Blue
            //style_createdCount.normal.textColor = new Color(0.60f, 0.60f, 0.0f);//DarkYellow
            //style_createdCount.normal.textColor = new Color(0.0f, 0.60f, 0.60f);//DarkCyan
            style_defaultTxt.normal.textColor = Color.white;
            style_defaultTxt.fontSize = 13;
            style_UseCounter.normal.textColor = new Color(0.30f, 0.80f, 0.30f);
            style_UseCounter.fontSize = 13;
            style_LastSpawnTime.normal.textColor = new Color(0.0f, 0.60f, 0.60f);
            style_LastSpawnTime.fontSize = 13;
            style_lastUnSpawnTime.normal.textColor = new Color(0.60f, 0.60f, 0.0f);
            style_lastUnSpawnTime.fontSize = 13;

        }
    }
#endif


}
#endif



