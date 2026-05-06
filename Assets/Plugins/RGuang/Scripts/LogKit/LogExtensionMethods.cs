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
        public static void Info(this string str) => RGuang.LogKit.Log.Info(str);
        public static void Info(this object obj) => RGuang.LogKit.Log.Info(obj);
        public static void ColorInfo(this string str, RGuang.LogKit.Color color) => RGuang.LogKit.Log.ColorInfo(color, str);
        public static void ColorInfo(this object obj, RGuang.LogKit.Color color) => RGuang.LogKit.Log.ColorInfo(color, obj);
        public static void ColorInfo(this string str, UnityEngine.Color color) => RGuang.LogKit.Log.ColorInfo(color, str);
        public static void ColorInfo(this object obj, UnityEngine.Color color) => RGuang.LogKit.Log.ColorInfo(color, obj);
        public static void ColorInfo(this string str, System.ConsoleColor color) => RGuang.LogKit.Log.ColorInfo(color, str);
        public static void ColorInfo(this object obj, System.ConsoleColor color) => RGuang.LogKit.Log.ColorInfo(color, obj);


        // ------------------------------------------------- DEBUG ---------------------------------------------------------
        public static void Debug(this string str) => RGuang.LogKit.Log.Debug(str);
        public static void Debug(this object obj) => RGuang.LogKit.Log.Debug(obj);
        public static void ColorDebug(this string str, RGuang.LogKit.Color color) => RGuang.LogKit.Log.ColorDebug(color, str);
        public static void ColorDebug(this object obj, RGuang.LogKit.Color color) => RGuang.LogKit.Log.ColorDebug(color, obj);
        public static void ColorDebug(this string str, UnityEngine.Color color) => RGuang.LogKit.Log.ColorDebug(color, str);
        public static void ColorDebug(this object obj, UnityEngine.Color color) => RGuang.LogKit.Log.ColorDebug(color, obj);
        public static void ColorDebug(this string str, System.ConsoleColor color) => RGuang.LogKit.Log.ColorDebug(color, str);
        public static void ColorDebug(this object obj, System.ConsoleColor color) => RGuang.LogKit.Log.ColorDebug(color, obj);


        // ------------------------------------------------- WARN ---------------------------------------------------------
        public static void Warn(this string str) => RGuang.LogKit.Log.Warn(str);
        public static void Warn(this object obj) => RGuang.LogKit.Log.Warn(obj);


        // ------------------------------------------------- ERROR ---------------------------------------------------------
        public static void Error(this string str) => RGuang.LogKit.Log.Error(str);
        public static void Error(this object obj) => RGuang.LogKit.Log.Error(obj);



        // ------------------------------------------------- COLOR STRING ---------------------------------------------------------
        public static string ColorStr(this string str, LogKit.Color color) => LogKit.Color.Format(str, color);
        public static string ColorStr(this object obj, LogKit.Color color) => LogKit.Color.Format(obj, color);
        public static string ColorStr(this string str, UnityEngine.Color color) => LogKit.Color.Format(str, color);
        public static string ColorStr(this object obj, UnityEngine.Color color) => LogKit.Color.Format(obj, color);
        public static string ColorStr(this string str, System.ConsoleColor color) => LogKit.Color.Format(str, color);
        public static string ColorStr(this object obj, System.ConsoleColor color) => LogKit.Color.Format(obj, color);
        public static string BlackStr(this string str) => LogKit.Color.Format(str, LogKit.Color.Black);
        public static string BlackStr(this object obj) => LogKit.Color.Format(obj, LogKit.Color.Black);
        public static string BlueStr(this string str) => LogKit.Color.Format(str, LogKit.Color.Blue);
        public static string BlueStr(this object obj) => LogKit.Color.Format(obj, LogKit.Color.Blue);
        public static string CyanStr(this string str) => LogKit.Color.Format(str, LogKit.Color.Cyan);
        public static string CyanStr(this object obj) => LogKit.Color.Format(obj, LogKit.Color.Cyan);
        public static string DarkBlueStr(this string str) => LogKit.Color.Format(str, LogKit.Color.DarkBlue);
        public static string DarkBlueStr(this object obj) => LogKit.Color.Format(obj, LogKit.Color.DarkBlue);
        public static string DarkCyanStr(this string str) => LogKit.Color.Format(str, LogKit.Color.DarkCyan);
        public static string DarkCyanStr(this object obj) => LogKit.Color.Format(obj, LogKit.Color.DarkCyan);
        public static string DarkGrayStr(this string str) => LogKit.Color.Format(str, LogKit.Color.DarkGray);
        public static string DarkGrayStr(this object obj) => LogKit.Color.Format(obj, LogKit.Color.DarkGray);
        public static string DarkGreenStr(this string str) => LogKit.Color.Format(str, LogKit.Color.DarkGreen);
        public static string DarkGreenStr(this object obj) => LogKit.Color.Format(obj, LogKit.Color.DarkGreen);
        public static string DarkMagentaStr(this string str) => LogKit.Color.Format(str, LogKit.Color.DarkMagenta);
        public static string DarkMagentaStr(this object obj) => LogKit.Color.Format(obj, LogKit.Color.DarkMagenta);
        public static string DarkRedStr(this string str) => LogKit.Color.Format(str, LogKit.Color.DarkRed);
        public static string DarkRedStr(this object obj) => LogKit.Color.Format(obj, LogKit.Color.DarkRed);
        public static string DarkYellowStr(this string str) => LogKit.Color.Format(str, LogKit.Color.DarkYellow);
        public static string DarkYellowStr(this object obj) => LogKit.Color.Format(obj, LogKit.Color.DarkYellow);
        public static string GrayStr(this string str) => LogKit.Color.Format(str, LogKit.Color.Gray);
        public static string GrayStr(this object obj) => LogKit.Color.Format(obj, LogKit.Color.Gray);
        public static string GreenStr(this string str) => LogKit.Color.Format(str, LogKit.Color.Green);
        public static string GreenStr(this object obj) => LogKit.Color.Format(obj, LogKit.Color.Green);
        public static string MagentaStr(this string str) => LogKit.Color.Format(str, LogKit.Color.Magenta);
        public static string MagentaStr(this object obj) => LogKit.Color.Format(obj, LogKit.Color.Magenta);
        public static string RedStr(this string str) => LogKit.Color.Format(str, LogKit.Color.Red);
        public static string RedStr(this object obj) => LogKit.Color.Format(obj, LogKit.Color.Red);
        public static string YellowStr(this string str) => LogKit.Color.Format(str, LogKit.Color.Yellow);
        public static string YellowStr(this object obj) => LogKit.Color.Format(obj, LogKit.Color.Yellow);
        public static string WhiteStr(this string str) => LogKit.Color.Format(str, LogKit.Color.White);
        public static string WhiteStr(this object obj) => LogKit.Color.Format(obj, LogKit.Color.White);

    }


}

