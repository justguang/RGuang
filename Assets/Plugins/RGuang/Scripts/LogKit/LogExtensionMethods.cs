/// <summary>
///********************************************
/// Author       ：  justguang
/// Description  ：  日志工具
///                  内有GC产生，适用于调试，如用在发布产品中建议优化
///********************************************/
/// <summary>

namespace RGuang.LogKit
{

    /// <summary>
    /// Log扩展
    /// </summary>
    public static class LogExtensionMethods
    {

        // ------------------------------------------------- INFO ---------------------------------------------------------
        public static void Info(this object obj, string log, params object[] args) => RGuang.LogKit.Log.Info(log, args);
        public static void Info(this object obj, object log) => RGuang.LogKit.Log.Info(log);
        public static void ColorInfo(this object obj, RGuang.LogKit.Color color, string log, params object[] args) => RGuang.LogKit.Log.ColorInfo(color, log, args);
        public static void ColorInfo(this object obj, UnityEngine.Color color, string log, params object[] args) => RGuang.LogKit.Log.ColorInfo(color, log, args);
        public static void ColorInfo(this object obj, System.ConsoleColor color, string log, params object[] args) => RGuang.LogKit.Log.ColorInfo(color, log, args);
        public static void ColorInfo(this object obj, RGuang.LogKit.Color color, object log) => RGuang.LogKit.Log.ColorInfo(color, log);
        public static void ColorInfo(this object obj, UnityEngine.Color color, object log) => RGuang.LogKit.Log.ColorInfo(color, log);
        public static void ColorInfo(this object obj, System.ConsoleColor color, object log) => RGuang.LogKit.Log.ColorInfo(color, log);


        // ------------------------------------------------- DEBUG ---------------------------------------------------------
        public static void Debug(this object obj, string log, params object[] args) => RGuang.LogKit.Log.Debug(log, args);
        public static void Debug(this object obj, object log) => RGuang.LogKit.Log.Debug(log);
        public static void ColorDebug(this object obj, RGuang.LogKit.Color color, string log, params object[] args) => RGuang.LogKit.Log.ColorDebug(color, log, args);
        public static void ColorDebug(this object obj, UnityEngine.Color color, string log, params object[] args) => RGuang.LogKit.Log.ColorDebug(color, log, args);
        public static void ColorDebug(this object obj, System.ConsoleColor color, string log, params object[] args) => RGuang.LogKit.Log.ColorDebug(color, log, args);
        public static void ColorDebug(this object obj, RGuang.LogKit.Color color, object log) => RGuang.LogKit.Log.ColorDebug(color, log);
        public static void ColorDebug(this object obj, UnityEngine.Color color, object log) => RGuang.LogKit.Log.ColorDebug(color, log);
        public static void ColorDebug(this object obj, System.ConsoleColor color, object log) => RGuang.LogKit.Log.ColorDebug(color, log);


        // ------------------------------------------------- WARN ---------------------------------------------------------
        public static void Warn(this object obj, string log, params object[] args) => RGuang.LogKit.Log.Warn(log, args);
        public static void Warn(this object obj, object log) => RGuang.LogKit.Log.Warn(log);


        // ------------------------------------------------- ERROR ---------------------------------------------------------
        public static void Error(this object obj, string log, params object[] args) => RGuang.LogKit.Log.Error(log, args);
        public static void Error(this object obj, object log) => RGuang.LogKit.Log.Error(log);



    }


}

