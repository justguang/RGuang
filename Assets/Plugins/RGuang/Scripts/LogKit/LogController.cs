///****************************************************************************
/// @fileName   ： RGuangLogKit.cs                                                                
/// @description： 日志配置管理                                                                                      
///****************************************************************************
using System;
using UnityEngine;
using RGuang.Attribute;



#if UNITY_EDITOR
using UnityEditor;
#endif

namespace RGuang.LogKit
{
    /**
     * UnityEngine.EventSystems.EventSystem                             -1000
     * TMPro.TextContainer                                              -110
     * TMPro.TextMeshPro                                                -105
     * TMPro.TextMeshProUGUI                                            -100
     * UnityEngine.Rendering.Universal.CinemachineUniversalPixelPerfect -1
     * 
     *  --- 默认时间 ---
     * 
     * UnityEngine.UI.ToggleGroup                                       10
     * 
     */
    [DefaultExecutionOrder(-10)]//脚本执行顺序
    [DisallowMultipleComponent]
    public sealed class LogController : MonoBehaviour
    {
        [Header("启用日志等级"), SerializeField, ReadWriteInspector(Mode.InPlayMode)]
        private LoggerLevel m_logLevel = LoggerLevel.Info | LoggerLevel.Debug | LoggerLevel.Warn | LoggerLevel.Error;

        [Header("日志信息前缀 - 头部标记字符"), SerializeField, ReadWriteInspector(Mode.InPlayMode)]
        private string m_logPrefix = "#";

        [Header("日志信息前缀 - True显示时间"), SerializeField, ReadWriteInspector(Mode.InPlayMode)]
        private bool m_enableTime = true;

        [Header("日志信息前缀 - True显示线程ID"), SerializeField, ReadWriteInspector(Mode.InPlayMode)]
        private bool m_enableThreadID = true;

        [Header("日志信息前缀与内容间隔符号"), SerializeField, ReadWriteInspector(Mode.InPlayMode)]
        private string m_logSeparate = ">>";

        [Header("True显示堆栈信息"), SerializeField, ReadWriteInspector(Mode.InPlayMode)]
        private bool m_enableTrace = false;

        [Header("True保存日志文件"), SerializeField, ReadWriteInspector(Mode.InPlayMode)]
        private bool m_enableSave = true;

        [SerializeField, HideInInspector]
        private string m_saveFileDirPath = string.Empty;


        //日志类型
        private readonly LoggerType m_loggerType = LoggerType.Unity;


        private void Awake()
        {
            RGuang.LogKit.LogConfig cfg = new RGuang.LogKit.LogConfig
            {
                LogLevel = m_logLevel,
                LoggerType = m_loggerType,

                LogPrefix = m_logPrefix,
                EnableTime = m_enableTime,
                EnableThreadID = m_enableThreadID,
                LogSeparate = m_logSeparate,

                EnableTrace = m_enableTrace,

                EnableSave = m_enableSave,
                SavePath = m_saveFileDirPath,
            };

            RGuang.LogKit.Log.InitSetting(cfg);

            RGuang.LogKit.Log.ColorInfo(Color.Gray, $" ↓↓↓RGuang.Info 日志初始化Start↓↓↓ 时间=>{DateTime.Now.ToString("yyyy-MM-dd.HH")}");
            RGuang.LogKit.Log.ColorInfo(Color.Cyan, cfg.ToString());

            RGuang.LogKit.Log.ColorInfo(Color.Gray, " 日志已启用 [Info] 等级 ");
            RGuang.LogKit.Log.ColorDebug(Color.Gray, " 日志已启用 [Debug] 等级 ");
            RGuang.LogKit.Log.Warn(" 日志已启用 [Warn] 等级 ");
            RGuang.LogKit.Log.Error(" 日志已启用 [Error] 等级 ");
            RGuang.LogKit.Log.ColorInfo(Color.Gray, "---------------- 分割线 ----------------------------");


            RGuang.LogKit.Log.TestPrint_Miku(RGuang.LogKit.Color.Red);
            RGuang.LogKit.Log.TestPrint_Doge2(RGuang.LogKit.Color.Magenta);
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Gray, "---------------- 分割线 ----------------------------");

            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.White, " -- 白 --");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Gray, "-- 灰 --");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Black, "-- 黑 --");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Red, "-- 红 --");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Green, "-- 绿 --");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Blue, "-- 蓝 --");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Yellow, "-- 黄 --");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Cyan, "-- 青 --");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Magenta, "-- 紫 --");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Gray, "---------------- 分割线 ----------------------------");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.DarkGray, "-- 暗灰 --");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.DarkRed, "-- 暗红 --");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.DarkGreen, "-- 暗绿 --");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.DarkBlue, "-- 暗蓝 --");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.DarkYellow, "-- 暗黄 --");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.DarkCyan, "-- 暗青 --");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.DarkMagenta, "-- 暗紫 --");
            RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Gray, $" ↑↑↑ RGuang.Info {RGuang.LogKit.Color.Cyan.Format("日志")}初始化End↑↑↑  {RGuang.LogKit.Color.Format("时间", Color.DarkYellow)}=>{DateTime.Now.ToString("yyyy-MM-dd.HH")}");



            UnityEngine.Debug.Log("UnityEngine.Debug.Log");
            UnityEngine.Debug.LogWarning("UnityEngine.Debug.LogWarning");
            UnityEngine.Debug.LogError("UnityEngine.Debug.LogError");

            //RGuang.ExcelKit.Example.Item item = null;
            //Debug.LogError(item.ToString());
            //throw new Exception("测试");


        }



    }


#if UNITY_EDITOR
    [CustomEditor(typeof(LogController))]
    public sealed class RGuangLogKitInspector : UnityEditor.Editor
    {
        #region Properties
        private SerializedProperty m_enableSave;
        private SerializedProperty m_saveFileDirPath;
        #endregion

        #region GUILabel
        private readonly GUIContent label_saveFileDirPath = new GUIContent("日志文件路径:");

        private readonly GUIStyle style_saveFileDirPath = new GUIStyle();
        #endregion


        #region SaveFileDirPath
        private string txt_saveFileDirPath;
        #endregion

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            serializedObject.Update();

            if (m_enableSave.boolValue == true)
            {
                EditorGUILayout.LabelField($"日志文件路径：{txt_saveFileDirPath}", style_saveFileDirPath);
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void OnEnable()
        {
            /** -- Properties -- */
            m_enableSave = serializedObject.FindProperty("m_enableSave");
            m_saveFileDirPath = serializedObject.FindProperty("m_saveFileDirPath");

            /** -- GUIStyle -- */
            //style_createdCount.normal.textColor = new Color(0.80f, 0.30f, 0.30f);//Red
            //style_createdCount.normal.textColor = new Color(0.30f, 0.80f, 0.30f);//Green
            //style_createdCount.normal.textColor = new Color(0.30f, 0.30f, 0.80f);//Blue
            //style_createdCount.normal.textColor = new Color(0.60f, 0.60f, 0.0f);//DarkYellow
            //style_createdCount.normal.textColor = new Color(0.0f, 0.60f, 0.60f);//DarkCyan
            style_saveFileDirPath.normal.textColor = new Color(0.0f, 0.50f, 0.70f);
            style_saveFileDirPath.fontSize = 13;

            if (EditorApplication.isPlayingOrWillChangePlaymode == true)
            {
                txt_saveFileDirPath = RGuang.LogKit.Log.Cfg.SavePath;
            }
        }

    }
#endif


}







