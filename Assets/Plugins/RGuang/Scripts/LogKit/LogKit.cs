/// <summary>
///********************************************
/// Author       ：  justguang
/// Description  ：  日志工具
///                  内有GC产生，适用于调试，如用在发布产品中建议优化
///********************************************/
/// <summary>
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading;
using UnityEngine;

namespace RGuang.LogKit
{
    #region  日志类型、日志等级
    /// <summary>
    /// 日志类型
    /// </summary>
    public enum LoggerType
    {
        /// <summary>
        /// unity类型的日志
        /// </summary>
        Unity,
        /// <summary>
        /// 控制台类型的日志
        /// </summary>
        Console
    }

    /// <summary>
    /// 日志等级
    /// </summary>
    [Flags]
    public enum LoggerLevel
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,
        /// <summary>
        /// 普通信息
        /// </summary>
        Info = 0x1,
        /// <summary>
        /// 调试嘻嘻
        /// </summary>
        Debug = 0x2,
        /// <summary>
        /// 警告信息
        /// </summary>
        Warn = 0x4,
        /// <summary>
        /// 错误信息
        /// </summary>
        Error = 0x8
    }
    #endregion

    #region 日志输出颜色
    public struct Color
    {
        //[ 0 ~ 1.0f ]
        private float r;
        private float g;
        private float b;
        private float a;
        /// <summary>
        /// Color
        /// </summary>
        /// <param name="r">[ 0 ~ 1.0f ]</param>
        /// <param name="g">[ 0 ~ 1.0f ]</param>
        /// <param name="b">[ 0 ~ 1.0f ]</param>
        /// <param name="a">[ 0 ~ 1.0f ]</param>
        public Color(float r, float g, float b, float a)
        {
            if (r < 0.0f) this.r = 0.0f;
            else if (r > 1.0f) this.r = 1.0f;
            else this.r = r;

            if (g < 0.0f) this.g = 0.0f;
            else if (g > 1.0f) this.g = 1.0f;
            else this.g = g;

            if (b < 0.0f) this.b = 0.0f;
            else if (b > 1.0f) this.b = 1.0f;
            else this.b = b;

            if (a < 0.0f) this.a = 0.0f;
            else if (a > 1.0f) this.a = 1.0f;
            else this.a = a;
        }
        public Color(float r, float g, float b)
        {
            if (r < 0.0f) this.r = 0.0f;
            else if (r > 1.0f) this.r = 1.0f;
            else this.r = r;

            if (g < 0.0f) this.g = 0.0f;
            else if (g > 1.0f) this.g = 1.0f;
            else this.g = g;

            if (b < 0.0f) this.b = 0.0f;
            else if (b > 1.0f) this.b = 1.0f;
            else this.b = b;

            this.a = 1.0f;
        }

        public float R
        {
            get => r;
            set
            {
                if (value < 0) { r = 0.0f; return; }
                if (value > 1.0f) { r = 1.0f; return; }
                r = value;
            }
        }
        public float G
        {
            get => g;
            set
            {
                if (value < 0) { g = 0.0f; return; }
                if (value > 1.0f) { g = 1.0f; return; }
                g = value;
            }
        }
        public float B
        {
            get => b;
            set
            {
                if (value < 0) { b = 0.0f; return; }
                if (value > 1.0f) { b = 1.0f; return; }
                b = value;
            }
        }
        public float A
        {
            get => a;
            set
            {
                if (value < 0) { a = 0.0f; return; }
                if (value > 1.0f) { a = 1.0f; return; }
                a = value;
            }
        }


        public static Color operator +(Color a, Color b) => new Color(a.R + b.R, a.G + b.G, a.B + b.B, a.A + b.A);
        public static Color operator -(Color a, Color b) => new Color(a.R - b.R, a.G - b.G, a.B - b.B, a.A - b.A);
        public static Color operator *(Color a, Color b) => new Color(a.R * b.R, a.G * b.G, a.B * b.B, a.A * b.A);
        public static Color operator *(Color a, float b) => new Color(a.R * b, a.G * b, a.B * b, a.A * b);
        public static Color operator *(float a, Color b) => new Color(a * b.R, a * b.G, a * b.B, a * b.A);
        public static Color operator /(Color a, Color b) => new Color(a.R / b.R, a.G / b.G, a.B / b.B, a.A / b.A);
        public static Color operator /(Color a, float b) => new Color(a.R / b, a.G / b, a.B / b, a.A / b);

        //将UnityEngine里的Color转换成LogKit里的Color
        public static implicit operator Color(UnityEngine.Color color) => new Color(color.r, color.g, color.b, color.a);
        //将LogKit里的Color转换成UnityEngine里的Color
        public static implicit operator UnityEngine.Color(Color color) => new UnityEngine.Color(color.R, color.G, color.B, color.A);
        //将System里的的ConsoleColor转换成LogKit里的Color
        public static implicit operator Color(ConsoleColor color) => Convert(color);

        public static implicit operator ConsoleColor(Color color)
        {
            /*
             * 方案一，缓存对照组，将ConsoleColor对应的Color值，缓存下来,
             *         (ConsoleColor.Black,       0.000f, 0.000f, 0.000f),  
             *         (ConsoleColor.DarkGray,    0.333f, 0.333f, 0.333f), 
             *         ......
             *         转化时遍历所有对照，通过计算最小欧几里得距离找到最接近的ConsoleColor
             *         
             *         优势省计算开销
             */


            //方案二：直接判断
            if (color.r > 0.50f)
            {
                /// DarkRed Red DarkMagenta Magenta DarkYellow Yellow Gray White
                if (color.g > 0.50f)
                {
                    /// DarkYellow Gray Yellow White
                    if (color.b > 0.50f)
                    {
                        if (color.b > 0.70f)
                        {
                            return ConsoleColor.White;/// White
                        }
                        return ConsoleColor.Gray;/// Gray
                    }
                    else
                    {
                        /// DarkYellow Yellow
                        if (color.g > 0.70f)
                        {
                            return ConsoleColor.Yellow;/// Yellow
                        }
                        return ConsoleColor.DarkYellow;/// DarkYellow
                    }
                }
                else
                {
                    /// DarkRed DarkMagenta Red Magenta
                    if (color.b > 0.50f)
                    {
                        if (color.b > 0.70f)
                        {
                            return ConsoleColor.Magenta;/// Magenta
                        }
                        return ConsoleColor.DarkMagenta;/// DarkMagenta
                    }
                    else
                    {
                        if (color.r > 0.70f)
                        {
                            return ConsoleColor.Red;/// Red
                        }
                        return ConsoleColor.DarkRed;/// DarkRed
                    }
                }
            }
            else
            {
                /// DarkGray Black DarkGreen Green DarkBlue Blue DarkCyan Cyan 
                if (color.g < 0.50f)
                {
                    /// Black DarkBlue Blue DarkGray
                    if (color.b < 0.50f)
                    {
                        /// Black DarkGray
                        if (color.b < 0.20f)
                        {
                            return ConsoleColor.Black;/// Black
                        }
                        return ConsoleColor.DarkGray;/// DarkGray
                    }
                    else
                    {
                        /// DarkBlue Blue
                        if (color.b > 0.70f)
                        {
                            return ConsoleColor.Blue;/// Blue
                        }
                        return ConsoleColor.DarkBlue;/// DarkBlue
                    }
                }
                else
                {
                    /// DarkGreen Green DarkCyan Cyan
                    if (color.b < 0.50f)
                    {
                        /// DarkGreen Green
                        if (color.b < 0.20f)
                        {
                            return ConsoleColor.Green;/// Green
                        }
                        return ConsoleColor.DarkGreen;/// DarkGreen
                    }
                    else
                    {
                        /// DarkCyan Cyan
                        if (color.b > 0.70f)
                        {
                            return ConsoleColor.Cyan;/// Cyan
                        }
                        return ConsoleColor.DarkCyan;/// DarkCyan
                    }
                }
            }
        }

        /// <summary>
        /// 将Color里的RGB转成十六进制
        /// </summary>
        /// <returns></returns>
        public string ToHexWithoutA() => string.Format("{0:X2}{1:X2}{2:X2}", (int)(R * 255), (int)(G * 255), (int)(B * 255));
        /// <summary>
        /// 将Color里的RGBA转成十六进制
        /// </summary>
        /// <returns></returns>
        public string ToHex() => string.Format("{0:X2}{1:X2}{2:X2}{3:X2}", (int)(R * 255), (int)(G * 255), (int)(B * 255), (int)(A * 255));
        /// <summary>
        /// 装饰指定字符串的颜色
        /// </summary>
        /// <param name="msg">指定字符串</param>
        /// <returns></returns>
        public string Format(string msg) => string.Format("<color=#{0:X2}{1:X2}{2:X2}>{3}</color>", (int)(R * 255), (int)(G * 255), (int)(B * 255), msg);
        /// <summary>
        /// 装饰指定对象的颜色
        /// </summary>
        /// <param name="obj">指定对象</param>
        /// <returns></returns>
        public string Format(object obj) => string.Format("<color=#{0:X2}{1:X2}{2:X2}>{3}</color>", (int)(R * 255), (int)(G * 255), (int)(B * 255), obj.ToString());
        /// <summary>
        /// 重写的ToString方法
        /// </summary>
        public override string ToString() => string.Format("R:{0},G:{1},B:{2},A:{3}", R, G, B, A);

        /// <summary>
        /// 将指定字符串显示为指定颜色
        /// </summary>
        /// <param name="msg">指定字符串</param>
        /// <param name="color">指定颜色</param>
        /// <returns></returns>
        public static string Format(string msg, RGuang.LogKit.Color color) => string.Format("<color=#{0:X2}{1:X2}{2:X2}>{3}</color>", (int)(color.R * 255), (int)(color.G * 255), (int)(color.B * 255), msg);

        /// <summary>
        /// 将指定对象显示为指定颜色
        /// </summary>
        /// <param name="obj">指定对象</param>
        /// <param name="color">指定颜色</param>
        /// <returns></returns>
        public static string Format(object obj, RGuang.LogKit.Color color) => string.Format("<color=#{0:X2}{1:X2}{2:X2}>{3}</color>", (int)(color.R * 255), (int)(color.G * 255), (int)(color.B * 255), obj.ToString());
        /// <summary>
        /// 将指定字符串显示为指定颜色
        /// </summary>
        /// <param name="msg">指定字符串</param>
        /// <param name="color">指定颜色</param>
        /// <returns></returns>
        public static string Format(string msg, UnityEngine.Color color) => string.Format("<color=#{0:X2}{1:X2}{2:X2}>{3}</color>", (int)(color.r * 255), (int)(color.g * 255), (int)(color.b * 255), msg);
        /// <summary>
        /// 将指定对象显示为指定颜色
        /// </summary>
        /// <param name="obj">指定对象</param>
        /// <param name="color">指定颜色</param>
        /// <returns></returns>
        public static string Format(object obj, UnityEngine.Color color) => string.Format("<color=#{0:X2}{1:X2}{2:X2}>{3}</color>", (int)(color.r * 255), (int)(color.g * 255), (int)(color.b * 255), obj.ToString());
        /// <summary>
        /// 类型转换 UnityEngine.Color => RGuang.LogKit.Color
        /// </summary>
        public static Color Convert(UnityEngine.Color color) => new Color(color.r, color.g, color.b, color.a);
        /// <summary>
        /// 类型转换 RGuang.LogKit.Color => UnityEngine.Color
        /// </summary>
        public static UnityEngine.Color Convert(Color color) => new UnityEngine.Color(color.r, color.g, color.b, color.a);
        /// <summary>
        /// 类型转换 ConsoleColor => RGuang.LogKit.Color 
        /// </summary>
        public static Color Convert(ConsoleColor color)
        {
            switch (color)
            {
                case ConsoleColor.Black: return new Color(0.0f, 0.0f, 0.0f, 1.0f);

                case ConsoleColor.DarkGreen: return new Color(0.0f, 0.5450f, 0.0f, 1.0f);
                case ConsoleColor.DarkBlue: return new Color(0.0f, 0.0f, 0.5450f, 1.0f);
                case ConsoleColor.DarkCyan: return new Color(0.0f, 0.5450f, 0.5450f, 1.0f);

                case ConsoleColor.Blue: return new Color(0.0f, 0.0f, 1.0f, 1.0f);
                case ConsoleColor.Green: return new Color(0.0f, 1.0f, 0.0f, 1.0f);
                case ConsoleColor.Cyan: return new Color(0.0f, 1.0f, 1.0f, 1.0f);

                case ConsoleColor.DarkGray: return new Color(0.3330f, 0.3330f, 0.3330f, 1.0f);

                case ConsoleColor.DarkRed: return new Color(0.5450f, 0.0f, 0.0f, 1.0f);
                case ConsoleColor.DarkMagenta: return new Color(0.5450f, 0.0f, 0.5450f, 1.0f);
                case ConsoleColor.DarkYellow: return new Color(0.5450f, 0.5450f, 0.0f, 1.0f);

                case ConsoleColor.Gray: return new Color(0.5450f, 0.5450f, 0.5450f, 1.0f);

                case ConsoleColor.Red: return new Color(1.0f, 0.0f, 0.0f, 1.0f);
                case ConsoleColor.Yellow: return new Color(1.0f, 1.0f, 0.0f, 1.0f);
                case ConsoleColor.Magenta: return new Color(1.0f, 0.0f, 1.0f, 1.0f);

                case ConsoleColor.White:
                default: return new Color(1.0f, 1.0f, 1.0f, 1.0f);
            }
        }
        public static string BlackStr(string str) => Format(str, Black);
        public static string BlackStr(object obj) => Format(obj, Black);
        public static string BlueStr(string str) => Format(str, Blue);
        public static string BlueStr(object obj) => Format(obj, Blue);
        public static string CyanStr(string str) => Format(str, Cyan);
        public static string CyanStr(object obj) => Format(obj, Cyan);
        public static string DarkBlueStr(string str) => Format(str, DarkBlue);
        public static string DarkBlueStr(object obj) => Format(obj, DarkBlue);
        public static string DarkCyanStr(string str) => Format(str, DarkCyan);
        public static string DarkCyanStr(object obj) => Format(obj, DarkCyan);
        public static string DarkGrayStr(string str) => Format(str, DarkGray);
        public static string DarkGrayStr(object obj) => Format(obj, DarkGray);
        public static string DarkGreenStr(string str) => Format(str, DarkGreen);
        public static string DarkGreenStr(object obj) => Format(obj, DarkGreen);
        public static string DarkMagentaStr(string str) => Format(str, DarkMagenta);
        public static string DarkMagentaStr(object obj) => Format(obj, DarkMagenta);
        public static string DarkRedStr(string str) => Format(str, DarkRed);
        public static string DarkRedStr(object obj) => Format(obj, DarkRed);
        public static string DarkYellowStr(string str) => Format(str, DarkYellow);
        public static string DarkYellowStr(object obj) => Format(obj, DarkYellow);
        public static string GrayStr(string str) => Format(str, Gray);
        public static string GrayStr(object obj) => Format(obj, Gray);
        public static string GreenStr(string str) => Format(str, Green);
        public static string GreenStr(object obj) => Format(obj, Green);
        public static string MagentaStr(string str) => Format(str, Magenta);
        public static string MagentaStr(object obj) => Format(obj, Magenta);
        public static string RedStr(string str) => Format(str, Red);
        public static string RedStr(object obj) => Format(obj, Red);
        public static string YellowStr(string str) => Format(str, Yellow);
        public static string YellowStr(object obj) => Format(obj, Yellow);
        public static string WhiteStr(string str) => Format(str, White);
        public static string WhiteStr(object obj) => Format(obj, White);
        public static Color Black => new Color(0.0f, 0.0f, 0.0f, 0.0f);
        public static Color Blue => new Color(0.0f, 0.0f, 1.0f, 1.0f);
        public static Color Cyan => new Color(0.0f, 1.0f, 1.0f, 1.0f);
        public static Color DarkBlue => new Color(0.0f, 0.0f, 0.540f, 1.0f);
        public static Color DarkCyan => new Color(0.0f, 0.540f, 0.540f, 1.0f);
        public static Color DarkGray => new Color(0.330f, 0.330f, 0.330f, 1.0f);
        public static Color DarkGreen => new Color(0.0f, 0.540f, 0.0f, 1.0f);
        public static Color DarkMagenta => new Color(0.540f, 0.0f, 0.540f, 1.0f);
        public static Color DarkRed => new Color(0.540f, 0.0f, 0.0f, 1.0f);
        public static Color DarkYellow => new Color(0.540f, 0.540f, 0.0f, 1.0f);
        public static Color Gray => new Color(0.540f, 0.540f, 0.540f, 1.0f);
        public static Color Green => new Color(0.0f, 1.0f, 0.0f, 1.0f);
        public static Color Magenta => new Color(1.0f, 0.0f, 1.0f, 1.0f);
        public static Color Red => new Color(1.0f, 0.0f, 0.0f, 1.0f);
        public static Color Yellow => new Color(1.0f, 1.0f, 0.0f, 1.0f);
        public static Color White => new Color(1.0f, 1.0f, 1.0f, 1.0f);

    }

    #endregion


    #region ILogger 接口， log配置
    internal interface ILogger
    {
        void Info(string msg, RGuang.LogKit.Color color);
        void Debug(string msg, RGuang.LogKit.Color color);
        void Warn(string msg);
        void Error(string msg);
        void Dispose();
    }


    /// <summary>
    /// Info 配置
    /// </summary>
    public sealed class LogConfig
    {
        /// <summary>
        /// 日志启用等级
        /// </summary>
        public LoggerLevel LogLevel = LoggerLevel.Info | LoggerLevel.Debug | LoggerLevel.Warn | LoggerLevel.Error;
        /// <summary>
        /// 日志类型【默认LoggerType.Console】
        /// </summary>
        public LoggerType LoggerType = LoggerType.Console;
        /// <summary>
        /// 前缀标记【默认 #】
        /// </summary>
        public string LogPrefix = "#";
        /// <summary>
        /// 是否显示时间标记【默认true，显示】
        /// </summary>
        public bool EnableTime = true;
        /// <summary>
        /// 是否显示线程ID【默认true，显示】
        /// </summary>
        public bool EnableThreadID = true;
        /// <summary>
        /// 标记与日志具体内容间隔符号【默认 >>】
        /// </summary>
        public string LogSeparate = ">";
        /// <summary>
        /// 是否显示具体堆栈的消息【默认true，显示】
        /// </summary>
        public bool EnableTrace = false;
        /// <summary>
        /// 是否将日志保存下来【默认true，保存】
        /// </summary>
        public bool EnableSave = true;
        /// <summary>
        /// 日志文件保存路径【默认当前运行程序的更目录下Logs文件夹下】
        /// </summary>
        public string SavePath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_savePath))
                {
                    if (LoggerType == LoggerType.Unity)
                    {
                        Type type = Type.GetType("UnityEngine.Application, UnityEngine");
                        string basePath = type.GetProperty("dataPath").GetValue(null).ToString();
                        _savePath = Directory.GetParent(basePath).ToString() + "/RGuangLog/";
                    }
                    else if (LoggerType == LoggerType.Console)
                    {
                        //_savePath = string.Format("{0}RGuangLog\\", AppDomain.CurrentDomain.BaseDirectory);
                        string dir = AppDomain.CurrentDomain.BaseDirectory;
                        if (!dir.EndsWith('/') && !dir.EndsWith("\\"))
                        {
                            dir = dir + "/";
                        }
                        _savePath = dir + "RGuangLog\\";
                    }
                }

                return _savePath;
            }

            set
            {
                if (string.IsNullOrWhiteSpace(value)) return;
                _savePath = value;

                if (!_savePath.EndsWith('/') && !_savePath.EndsWith("\\"))
                {
                    _savePath = _savePath + "/";
                }
            }

        }
        private string _savePath = string.Empty;

        /// <summary>
        /// 日志文件保存的名字
        /// 新日志数据覆盖文件内原数据 =》日志文件名【年-月-日@文件名】
        /// 新日志数据不覆盖文件内原数据 =》日志文件名【年-月-日[时]@文件名】
        /// </summary>
        public string SaveName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_saveName))
                {
                    _saveName = "Log.log";
                }
                return _saveName;
            }
        }
        private string _saveName = string.Empty;

        /// <summary>
        /// 系统默认语言代码 （如“zh-CN”）
        /// </summary>
        public string LanguageCode
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_languageCode))
                {
                    _languageCode = CultureInfo.InstalledUICulture.Name;
                }
                return _languageCode;
            }
        }
        private string _languageCode = string.Empty;

        /// <summary>
        /// 系统语言本地化名称（如“中文(简体)”）
        /// </summary>
        public string NativeLanguage
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_nativeLanguage))
                {
                    _nativeLanguage = CultureInfo.InstalledUICulture.NativeName;
                }
                return _nativeLanguage;
            }
        }
        private string _nativeLanguage = string.Empty;

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"LanguageCode[{LanguageCode.CyanStr()}], NativeLanguage[{NativeLanguage.GreenStr()}]. 日志类型 [{LoggerType}]");
            sb.Append($"\n日志启用等级：");
            if ((LogLevel & LoggerLevel.Info) != 0)
                sb.Append("Info、");
            if ((LogLevel & LoggerLevel.Debug) != 0)
                sb.Append("Debug、");
            if ((LogLevel & LoggerLevel.Warn) != 0)
                sb.Append("Warn、");
            if ((LogLevel & LoggerLevel.Error) != 0)
                sb.Append("Error、");

            sb.Append($"\n日志显示时间 [{EnableTime}]");
            sb.Append($"\n日志显示显示线程ID [{EnableThreadID}]");
            sb.Append($"\n日志显示具体堆栈信息 [{EnableTrace}]");
            sb.Append($"\n日志内容前缀标记 [{LogPrefix}]");
            sb.Append($"\n日志前缀与具体内容分割符号 [{LogSeparate}]");
            sb.Append($"\n日志是否保存到日志文件 [{EnableSave}]");
            sb.Append($"\n日志文件保存路径 [{SavePath.GreenStr()}]");
            sb.Append($"\n日志保存的文件名 [{LanguageCode + DateTime.UtcNow.ToLocalTime().ToString("yyyy-MM-dd.HH@") + SaveName}]");

            return sb.ToString();
        }
    }
    #endregion



    #region RLog 日志核心
    /// <summary>
    /// 日志工具核心类
    /// </summary>
    public sealed class Log
    {
        #region Unity Logger
        /// <summary>
        /// unity类型的输出日志
        /// </summary>
        private class UnityLogger : ILogger
        {
            ~UnityLogger()
            {
                Dispose();
            }

            private Type type = Type.GetType("UnityEngine.Debug, UnityEngine");
            public UnityLogger() => UnityEngine.Application.logMessageReceivedThreaded += OnUnityLogReceivedThreaded;

            /**
             * Unity全局异常事件监听：
             *      UnityEngine.Application.logMessageReceivedThreaded += OnUnityLogReceivedThreaded;
             */
            private static void OnUnityLogReceivedThreaded(string msg, string stackTrace, UnityEngine.LogType logType)
            {
                if (LogKit.Log.Cfg.LoggerType.Equals(LoggerType.Unity) && LogKit.Log.Cfg.EnableSave)
                {
                    switch (logType)
                    {
                        //【断言】+前缀符号+时间+线程ID+分割符号+信息内容
                        case LogType.Assert:
                            msg = string.Format("[断言]{0}{1}{2}{3}{4}\n\t堆栈:\n\t\t{5}",
                            LogKit.Log.Cfg.LogPrefix,
                            LogKit.Log.Cfg.EnableTime ? DateTime.UtcNow.ToLocalTime().ToString("HH:mm:ss.ffff") + " " : null,
                            LogKit.Log.Cfg.EnableThreadID ? LogKit.Log.GetThreadID() + " " : null,
                            LogKit.Log.Cfg.LogSeparate + " ",
                            msg,
                            stackTrace);

                            break;
                        case LogType.Exception:
                            msg = string.Format("[异常]{0}{1}{2}{3}{4}\n\t堆栈:\n\t\t{5}",
                            LogKit.Log.Cfg.LogPrefix,
                            LogKit.Log.Cfg.EnableTime ? DateTime.UtcNow.ToLocalTime().ToString("HH:mm:ss.ffff") + " " : null,
                            LogKit.Log.Cfg.EnableThreadID ? LogKit.Log.GetThreadID() + " " : null,
                            LogKit.Log.Cfg.LogSeparate + " ",
                            msg,
                            stackTrace);

                            break;
                        default:
                            break;
                    }

                    LogKit.Log.WriteToFile(msg);
                }
            }

            public void Info(string msg, RGuang.LogKit.Color color)
            {
                msg = string.Format("[信息]{0}", UnityInfoColor(msg, color));
                type.GetMethod("Log", new Type[] { typeof(object) }).Invoke(null, new object[] { msg });
            }
            public void Debug(string msg, RGuang.LogKit.Color color)
            {
                msg = string.Format("[信息]{0}", UnityInfoColor(msg, color));
                type.GetMethod("Log", new Type[] { typeof(object) }).Invoke(null, new object[] { msg });
            }
            public void Warn(string msg)
            {
                msg = UnityInfoColor(string.Format("[警告]{0}", msg), RGuang.LogKit.Color.Yellow);
                //msg = string.Format("[警告]{0}", msg);
                type.GetMethod("LogWarning", new Type[] { typeof(object) }).Invoke(null, new object[] { msg });
            }
            public void Error(string msg)
            {
                msg = UnityInfoColor(string.Format("[错误]{0}", msg), RGuang.LogKit.Color.Red);
                //msg = string.Format("[错误]{0}", msg);
                type.GetMethod("LogError", new Type[] { typeof(object) }).Invoke(null, new object[] { msg });
            }
            public void Dispose()
            {
                type = null;
                UnityEngine.Application.logMessageReceivedThreaded -= OnUnityLogReceivedThreaded;
            }
            private string UnityInfoColor(string msg, RGuang.LogKit.Color color)
            {
                return string.Format("<color=#{0}>{1}</color>", color.ToHexWithoutA(), msg);
            }

        }
        #endregion

        #region ConsoleLogger
        /// <summary>
        /// 控制台类型的输出日志
        /// </summary>
        private class ConsoleLogger : ILogger
        {
            ~ConsoleLogger()
            {
                Dispose();
            }
            public ConsoleLogger() => System.AppDomain.CurrentDomain.FirstChanceException += FirstChanceException;

            /**
             * Console全局异常事件监听：
             *      System.AppDomain.CurrentDomain.FirstChanceException += FirstChanceException;
             */
            private static void FirstChanceException(object? sender, FirstChanceExceptionEventArgs e)
            {
                if (LogKit.Log.Cfg.LoggerType.Equals(LoggerType.Console) && LogKit.Log.Cfg.EnableSave)
                {
                    StringBuilder sb = new StringBuilder(DecorateLog(e.Exception.Message, false));
                    sb.Insert(0, "[异常] ");
                    sb.AppendFormat("\n\t堆栈:\n\t\t{0}", e.Exception.StackTrace);
                    Console.WriteLine(sb.ToString());
                    LogKit.Log.WriteToFile(sb.ToString());
                }
            }
            public void Info(string msg, RGuang.LogKit.Color color)
            {
                WriteConsoleInfo(string.Format("[信息]{0}", msg), color);
            }
            public void Debug(string msg, RGuang.LogKit.Color color)
            {
                WriteConsoleInfo(string.Format("[调试]{0}", msg), color);
            }
            public void Warn(string msg)
            {
                WriteConsoleInfo(string.Format("[警告]{0}", msg), RGuang.LogKit.Color.Yellow);
            }
            public void Error(string msg)
            {
                WriteConsoleInfo(string.Format("[错误]{0}", msg), RGuang.LogKit.Color.Red);
            }
            public void Dispose()
            {
                System.AppDomain.CurrentDomain.FirstChanceException -= FirstChanceException;
            }
            private void WriteConsoleInfo(string msg, RGuang.LogKit.Color color)
            {
                Console.ForegroundColor = (ConsoleColor)color;
                Console.WriteLine(msg);
                Console.ForegroundColor = ConsoleColor.Gray;
            }

        }
        #endregion


        /// <summary>
        /// 日志配置
        /// </summary>
        public static LogConfig Cfg
        {
            get
            {
                if (_cfg == null) throw new Exception("日志 [RGuang.Kit.Info] 未初始化. 请使用[RGuang.Kit.Info.InitSetting]进行初始化.");
                return _cfg;
            }
            private set => _cfg = value;
        }
        private static LogConfig _cfg = null;
        /// <summary>
        /// 日志输出
        /// </summary>
        private static ILogger Logger;
        /// <summary>
        /// 日志写入文件 StreamWriter
        /// </summarmsgy>
        //private static StreamWriter logFileWriter = null;
        /// <summary>
        /// 日志写入文件 FileStream
        /// </summary>
        //private static FileStream logFileStream = null;



        /// <summary>
        /// 日志初始化
        /// </summary>
        /// <param name="logConfig">日志配置【默认null，自动配置】</param>
        public static void InitSetting(LogConfig logConfig = null)
        {
            if (logConfig == null) logConfig = new LogConfig();
            RGuang.LogKit.Log.Cfg = logConfig;

            if (Logger != null) Logger.Dispose();

            if (Cfg.LoggerType == LoggerType.Console)
            {
                //Console
                Logger = new ConsoleLogger();
            }
            else if (Cfg.LoggerType == LoggerType.Unity)
            {
                //Unity
                Logger = new UnityLogger();
            }

            if (Directory.Exists(Cfg.SavePath) == false) Directory.CreateDirectory(Cfg.SavePath);

        }

        #region --- TEST PRINT ---
        /// <summary>
        /// 测试打印 【初音未来】
        /// <param name="colorLog">颜色</param>
        public static void TestPrint_Miku(Color color)
        {
            /**
             *_______________#########_______________________
             *______________############_____________________
             *______________#############____________________
             *_____________##__###########___________________
             *____________###__######_#####__________________
             *____________###_#######___####_________________
             *___________###__##########_####________________
             *__________####__###########_####_______________
             *________#####___###########__#####_____________
             *_______######___###_########___#####___________
             *_______#####___###___########___######_________
             *______######___###__###########___######_______
             *_____######___####_##############__######______
             *____#######__#####################_#######_____
             *____#######__##############################____
             *___#######__######_#################_#######___
             *___#######__######_######_#########___######___
             *___#######____##__######___######_____######___
             *___#######________######____#####_____#####____
             *____######________#####_____#####_____####_____
             *_____#####________####______#####_____###______
             *______#####______;###________###______#________
             *________##_______####________####______________
             */


            {
                Log.Info(" ");
                Log.ColorInfo(color, "_______________#########_______________________");
                Log.ColorInfo(color, "______________############_____________________");
                Log.ColorInfo(color, "______________#############____________________");
                Log.ColorInfo(color, "_____________##__###########___________________");
                Log.ColorInfo(color, "____________###__######_#####__________________");
                Log.ColorInfo(color, "____________###_#######___####_________________");
                Log.ColorInfo(color, "___________###__##########_####________________");
                Log.ColorInfo(color, "__________####__###########_####_______________");
                Log.ColorInfo(color, "________#####___###########__#####_____________");
                Log.ColorInfo(color, "_______######___###_########___#####___________");
                Log.ColorInfo(color, "_______#####___###___########___######_________");
                Log.ColorInfo(color, "______######___###__###########___######_______");
                Log.ColorInfo(color, "_____######___####_##############__######______");
                Log.ColorInfo(color, "____#######__#####################_#######_____");
                Log.ColorInfo(color, "____#######__##############################____");
                Log.ColorInfo(color, "___#######__######_#################_#######___");
                Log.ColorInfo(color, "___#######__######_######_#########___######___");
                Log.ColorInfo(color, "___#######____##__######___######_____######___");
                Log.ColorInfo(color, "___#######________######____#####_____#####____");
                Log.ColorInfo(color, "____######________#####_____#####_____####_____");
                Log.ColorInfo(color, "_____#####________####______#####_____###______");
                Log.ColorInfo(color, "______#####______;###________###______#________");
                Log.ColorInfo(color, "________##_______####________####______________");
                Log.Info(" ");
            }

        }

        /// <summary>
        /// 测试打印【Doge】
        /// </summary>
        public static void TestPrint_Doge(Color color)
        {
            /**                                                                          
             *          .,:,,,                                        .::,,,::.          
             *        .::::,,;;,                                  .,;;:,,....:i:         
             *        :i,.::::,;i:.      ....,,:::::::::,....   .;i:,.  ......;i.        
             *        :;..:::;::::i;,,:::;:,,,,,,,,,,..,.,,:::iri:. .,:irsr:,.;i.        
             *        ;;..,::::;;;;ri,,,.                    ..,,:;s1s1ssrr;,.;r,        
             *        :;. ,::;ii;:,     . ...................     .;iirri;;;,,;i,        
             *        ,i. .;ri:.   ... ............................  .,,:;:,,,;i:        
             *        :s,.;r:... ....................................... .::;::s;        
             *        ,1r::. .............,,,.,,:,,........................,;iir;        
             *        ,s;...........     ..::.,;:,,.          ...............,;1s        
             *       :i,..,.              .,:,,::,.          .......... .......;1,       
             *      ir,....:rrssr;:,       ,,.,::.     .r5S9989398G95hr;. ....,.:s,      
             *     ;r,..,s9855513XHAG3i   .,,,,,,,.  ,S931,.,,.;s;s&BHHA8s.,..,..:r:     
             *    :r;..rGGh,  :SAG;;G@BS:.,,,,,,,,,.r83:      hHH1sXMBHHHM3..,,,,.ir.    
             *   ,si,.1GS,   sBMAAX&MBMB5,,,,,,:,,.:&8       3@HXHBMBHBBH#X,.,,,,,,rr    
             *   ;1:,,SH:   .A@&&B#&8H#BS,,,,,,,,,.,5XS,     3@MHABM&59M#As..,,,,:,is,   
             *  .rr,,,;9&1   hBHHBB&8AMGr,,,,,,,,,,,:h&&9s;   r9&BMHBHMB9:  . .,,,,;ri.  
             *  :1:....:5&XSi;r8BMBHHA9r:,......,,,,:ii19GG88899XHHH&GSr.      ...,:rs.  
             *  ;s.     .:sS8G8GG889hi.        ....,,:;:,.:irssrriii:,.        ...,,i1,  
             *  ;1,         ..,....,,isssi;,        .,,.                      ....,.i1,  
             *  ;h:               i9HHBMBBHAX9:         .                     ...,,,rs,  
             *  ,1i..            :A#MBBBBMHB##s                             ....,,,;si.  
             *  .r1,..        ,..;3BMBBBHBB#Bh.     ..                    ....,,,,,i1;   
             *   :h;..       .,..;,1XBMMMMBXs,.,, .. :: ,.               ....,,,,,,ss.   
             *    ih: ..    .;;;, ;;:s58A3i,..    ,. ,.:,,.             ...,,,,,:,s1,    
             *    .s1,....   .,;sh,  ,iSAXs;.    ,.  ,,.i85            ...,,,,,,:i1;     
             *     .rh: ...     rXG9XBBM#M#MHAX3hss13&&HHXr         .....,,,,,,,ih;      
             *      .s5: .....    i598X&&A&AAAAAA&XG851r:       ........,,,,:,,sh;       
             *      . ihr, ...  .         ..                    ........,,,,,;11:.       
             *         ,s1i. ...  ..,,,..,,,.,,.,,.,..       ........,,.,,.;s5i.         
             *          .:s1r,......................       ..............;shs,           
             *          . .:shr:.  ....                 ..............,ishs.             
             *              .,issr;,... ...........................,is1s;.               
             *                 .,is1si;:,....................,:;ir1sr;,                  
             *                    ..:isssssrrii;::::::;;iirsssssr;:..                    
             *                         .,::iiirsssssssssrri;;:.                      
             */

            {

                Log.Info(" ");
                Log.ColorInfo(color, "          .,:,,,                                        .::,,,::.          ");
                Log.ColorInfo(color, "        .::::,,;;,                                  .,;;:,,....:i:         ");
                Log.ColorInfo(color, "        :i,.::::,;i:.      ....,,:::::::::,....   .;i:,.  ......;i.        ");
                Log.ColorInfo(color, "        :;..:::;::::i;,,:::;:,,,,,,,,,,..,.,,:::iri:. .,:irsr:,.;i.        ");
                Log.ColorInfo(color, "        ;;..,::::;;;;ri,,,.                    ..,,:;s1s1ssrr;,.;r,        ");
                Log.ColorInfo(color, "        :;. ,::;ii;:,     . ...................     .;iirri;;;,,;i,        ");
                Log.ColorInfo(color, "        ,i. .;ri:.   ... ............................  .,,:;:,,,;i:        ");
                Log.ColorInfo(color, "        :s,.;r:... ....................................... .::;::s;        ");
                Log.ColorInfo(color, "        ,1r::. .............,,,.,,:,,........................,;iir;        ");
                Log.ColorInfo(color, "        ,s;...........     ..::.,;:,,.          ...............,;1s        ");
                Log.ColorInfo(color, "       :i,..,.              .,:,,::,.          .......... .......;1,       ");
                Log.ColorInfo(color, "      ir,....:rrssr;:,       ,,.,::.     .r5S9989398G95hr;. ....,.:s,      ");
                Log.ColorInfo(color, "     ;r,..,s9855513XHAG3i   .,,,,,,,.  ,S931,.,,.;s;s&BHHA8s.,..,..:r:     ");
                Log.ColorInfo(color, "    :r;..rGGh,  :SAG;;G@BS:.,,,,,,,,,.r83:      hHH1sXMBHHHM3..,,,,.ir.    ");
                Log.ColorInfo(color, "   ,si,.1GS,   sBMAAX&MBMB5,,,,,,:,,.:&8       3@HXHBMBHBBH#X,.,,,,,,rr    ");
                Log.ColorInfo(color, "   ;1:,,SH:   .A@&&B#&8H#BS,,,,,,,,,.,5XS,     3@MHABM&59M#As..,,,,:,is,   ");
                Log.ColorInfo(color, "  .rr,,,;9&1   hBHHBB&8AMGr,,,,,,,,,,,:h&&9s;   r9&BMHBHMB9:  . .,,,,;ri.  ");
                Log.ColorInfo(color, "  :1:....:5&XSi;r8BMBHHA9r:,......,,,,:ii19GG88899XHHH&GSr.      ...,:rs.  ");
                Log.ColorInfo(color, "  ;s.     .:sS8G8GG889hi.        ....,,:;:,.:irssrriii:,.        ...,,i1,  ");
                Log.ColorInfo(color, "  ;1,         ..,....,,isssi;,        .,,.                      ....,.i1,  ");
                Log.ColorInfo(color, "  ;h:               i9HHBMBBHAX9:         .                     ...,,,rs,  ");
                Log.ColorInfo(color, "  ,1i..            :A#MBBBBMHB##s                             ....,,,;si.  ");
                Log.ColorInfo(color, "  .r1,..        ,..;3BMBBBHBB#Bh.     ..                    ....,,,,,i1;   ");
                Log.ColorInfo(color, "   :h;..       .,..;,1XBMMMMBXs,.,, .. :: ,.               ....,,,,,,ss.   ");
                Log.ColorInfo(color, "    ih: ..    .;;;, ;;:s58A3i,..    ,. ,.:,,.             ...,,,,,:,s1,    ");
                Log.ColorInfo(color, "    .s1,....   .,;sh,  ,iSAXs;.    ,.  ,,.i85            ...,,,,,,:i1;     ");
                Log.ColorInfo(color, "     .rh: ...     rXG9XBBM#M#MHAX3hss13&&HHXr         .....,,,,,,,ih;      ");
                Log.ColorInfo(color, "      .s5: .....    i598X&&A&AAAAAA&XG851r:       ........,,,,:,,sh;       ");
                Log.ColorInfo(color, "      . ihr, ...  .         ..                    ........,,,,,;11:.       ");
                Log.ColorInfo(color, "         ,s1i. ...  ..,,,..,,,.,,.,,.,..       ........,,.,,.;s5i.         ");
                Log.ColorInfo(color, "          .:s1r,......................       ..............;shs,           ");
                Log.ColorInfo(color, "          . .:shr:.  ....                 ..............,ishs.             ");
                Log.ColorInfo(color, "              .,issr;,... ...........................,is1s;.               ");
                Log.ColorInfo(color, "                 .,is1si;:,....................,:;ir1sr;,                  ");
                Log.ColorInfo(color, "                    ..:isssssrrii;::::::;;iirsssssr;:..                    ");
                Log.ColorInfo(color, "                         .,::iiirsssssssssrri;;:.                      ");
                Log.Info(" ");
            }
        }

        /// <summary>
        /// 测试打印 【Doge2】
        /// </summary>
        /// <param name="colorLog"></param>
        public static void TestPrint_Doge2(Color color)
        {

            /***
            * ░░░░░░░░░░░░░░░░░░░░░░░░▄░░
            * ░░░░░░░░░▐█░░░░░░░░░░░▄▀▒▌░
            * ░░░░░░░░▐▀▒█░░░░░░░░▄▀▒▒▒▐
            * ░░░░░░░▐▄▀▒▒▀▀▀▀▄▄▄▀▒▒▒▒▒▐
            * ░░░░░▄▄▀▒░▒▒▒▒▒▒▒▒▒█▒▒▄█▒▐
            * ░░░▄▀▒▒▒░░░▒▒▒░░░▒▒▒▀██▀▒▌
            * ░░▐▒▒▒▄▄▒▒▒▒░░░▒▒▒▒▒▒▒▀▄▒▒
            * ░░▌░░▌█▀▒▒▒▒▒▄▀█▄▒▒▒▒▒▒▒█▒▐
            * ░▐░░░▒▒▒▒▒▒▒▒▌██▀▒▒░░░▒▒▒▀▄
            * ░▌░▒▄██▄▒▒▒▒▒▒▒▒▒░░░░░░▒▒▒▒
            * ▀▒▀▐▄█▄█▌▄░▀▒▒░░░░░░░░░░▒▒▒
            */

            {

                Log.Info(" ");
                Log.ColorInfo(color, "  ░░░░░░░░░░░░░░░░░░░░░░░░▄░░  ");
                Log.ColorInfo(color, "  ░░░░░░░░░▐█░░░░░░░░░░░▄▀▒▌░  ");
                Log.ColorInfo(color, "  ░░░░░░░░▐▀▒█░░░░░░░░▄▀▒▒▒▐  ");
                Log.ColorInfo(color, "  ░░░░░░░▐▄▀▒▒▀▀▀▀▄▄▄▀▒▒▒▒▒▐  ");
                Log.ColorInfo(color, "  ░░░░░▄▄▀▒░▒▒▒▒▒▒▒▒▒█▒▒▄█▒▐  ");
                Log.ColorInfo(color, "  ░░░▄▀▒▒▒░░░▒▒▒░░░▒▒▒▀██▀▒▌  ");
                Log.ColorInfo(color, "  ░░▐▒▒▒▄▄▒▒▒▒░░░▒▒▒▒▒▒▒▀▄▒▒  ");
                Log.ColorInfo(color, "  ░░▌░░▌█▀▒▒▒▒▒▄▀█▄▒▒▒▒▒▒▒█▒▐  ");
                Log.ColorInfo(color, "  ░▐░░░▒▒▒▒▒▒▒▒▌██▀▒▒░░░▒▒▒▀▄  ");
                Log.ColorInfo(color, "  ░▌░▒▄██▄▒▒▒▒▒▒▒▒▒░░░░░░▒▒▒▒  ");
                Log.ColorInfo(color, "  ▀▒▀▐▄█▄█▌▄░▀▒▒░░░░░░░░░░▒▒▒  ");
                Log.Info(" ");

            }

        }

        /// <summary>
        /// 测试打印 【FUCK BUG】
        /// </summary>
        /// <param name="colorLog"></param>
        public static void TestPrint_FuckBug(Color color)
        {
            /***
            *
            *   █████▒█    ██  ▄████▄   ██ ▄█▀       ██████╗ ██╗   ██╗ ██████╗
            * ▓██   ▒ ██  ▓██▒▒██▀ ▀█   ██▄█▒        ██╔══██╗██║   ██║██╔════╝
            * ▒████ ░▓██  ▒██░▒▓█    ▄ ▓███▄░        ██████╔╝██║   ██║██║  ███╗
            * ░▓█▒  ░▓▓█  ░██░▒▓▓▄ ▄██▒▓██ █▄        ██╔══██╗██║   ██║██║   ██║
            * ░▒█░   ▒▒█████▓ ▒ ▓███▀ ░▒██▒ █▄       ██████╔╝╚██████╔╝╚██████╔╝
            *  ▒ ░   ░▒▓▒ ▒ ▒ ░ ░▒ ▒  ░▒ ▒▒ ▓▒       ╚═════╝  ╚═════╝  ╚═════╝
            *  ░     ░░▒░ ░ ░   ░  ▒   ░ ░▒ ▒░
            *  ░ ░    ░░░ ░ ░ ░        ░ ░░ ░
            *           ░     ░ ░      ░  ░
            */

            {

                Log.Info(" ");
                Log.ColorInfo(color, "   █████▒█    ██  ▄████▄   ██ ▄█▀       ██████╗ ██╗   ██╗ ██████╗");
                Log.ColorInfo(color, " ▓██   ▒ ██  ▓██▒▒██▀ ▀█   ██▄█▒        ██╔══██╗██║   ██║██╔════╝");
                Log.ColorInfo(color, " ▒████ ░▓██  ▒██░▒▓█    ▄ ▓███▄░        ██████╔╝██║   ██║██║  ███╗");
                Log.ColorInfo(color, " ░▓█▒  ░▓▓█  ░██░▒▓▓▄ ▄██▒▓██ █▄        ██╔══██╗██║   ██║██║   ██║");
                Log.ColorInfo(color, " ░▒█░   ▒▒█████▓ ▒ ▓███▀ ░▒██▒ █▄       ██████╔╝╚██████╔╝╚██████╔╝");
                Log.ColorInfo(color, "  ▒ ░   ░▒▓▒ ▒ ▒ ░ ░▒ ▒  ░▒ ▒▒ ▓▒       ╚═════╝  ╚═════╝  ╚═════╝");
                Log.ColorInfo(color, "  ░     ░░▒░ ░ ░   ░  ▒   ░ ░▒ ▒░");
                Log.ColorInfo(color, "  ░ ░    ░░░ ░ ░ ░        ░ ░░ ░");
                Log.ColorInfo(color, "           ░     ░ ░      ░  ░");
                Log.Info(" ");
            }

        }

        /// <summary>
        /// 测试打印 【DaBiDou】
        /// </summary>
        /// <param name="colorLog"></param>
        public static void TestPrint_DaBiDou(Color color)
        {
            /***
             *                                         ,s555SB@@&                          
             *                                      :9H####@@@@@Xi                        
             *                                     1@@@@@@@@@@@@@@8                       
             *                                   ,8@@@@@@@@@B@@@@@@8                      
             *                                  :B@@@@X3hi8Bs;B@@@@@Ah,                   
             *             ,8i                  r@@@B:     1S ,M@@@@@@#8;                 
             *            1AB35.i:               X@@8 .   SGhr ,A@@@@@@@@S                
             *            1@h31MX8                18Hhh3i .i3r ,A@@@@@@@@@5               
             *            ;@&i,58r5                 rGSS:     :B@@@@@@@@@@A               
             *             1#i  . 9i                 hX.  .: .5@@@@@@@@@@@1               
             *              sG1,  ,G53s.              9#Xi;hS5 3B@@@@@@@B1                
             *               .h8h.,A@@@MXSs,           #@H1:    3ssSSX@1                  
             *               s ,@@@@@@@@@@@@Xhi,       r#@@X1s9M8    .GA981               
             *               ,. rS8H#@@@@@@@@@@#HG51;.  .h31i;9@r    .8@@@@BS;i;          
             *                .19AXXXAB@@@@@@@@@@@@@@#MHXG893hrX#XGGXM@@@@@@@@@@MS        
             *                s@@MM@@@hsX#@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@&,      
             *              :GB@#3G@@Brs ,1GM@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@B,     
             *            .hM@@@#@@#MX 51  r;iSGAM@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@8     
             *          :3B@@@@@@@@@@@&9@h :Gs   .;sSXH@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@:    
             *      s&HA#@@@@@@@@@@@@@@M89A;.8S.       ,r3@@@@@@@@@@@@@@@@@@@@@@@@@@@r    
             *   ,13B@@@@@@@@@@@@@@@@@@@5 5B3 ;.         ;@@@@@@@@@@@@@@@@@@@@@@@@@@@i    
             *  5#@@#&@@@@@@@@@@@@@@@@@@9  .39:          ;@@@@@@@@@@@@@@@@@@@@@@@@@@@;    
             *  9@@@X:MM@@@@@@@@@@@@@@@#;    ;31.         H@@@@@@@@@@@@@@@@@@@@@@@@@@:    
             *   SH#@B9.rM@@@@@@@@@@@@@B       :.         3@@@@@@@@@@@@@@@@@@@@@@@@@@5    
             *     ,:.   9@@@@@@@@@@@#HB5                 .M@@@@@@@@@@@@@@@@@@@@@@@@@B    
             *           ,ssirhSM@&1;i19911i,.             s@@@@@@@@@@@@@@@@@@@@@@@@@@S   
             *              ,,,rHAri1h1rh&@#353Sh:          8@@@@@@@@@@@@@@@@@@@@@@@@@#:  
             *            .A3hH@#5S553&@@#h   i:i9S          #@@@@@@@@@@@@@@@@@@@@@@@@@A.
             *
             *
             *    又看源码，看你妹妹呀！
             */

            {
                Log.Info(" ");
                Log.ColorInfo(color, "                                         ,s555SB@@&                          ");
                Log.ColorInfo(color, "                                      :9H####@@@@@Xi                        ");
                Log.ColorInfo(color, "                                     1@@@@@@@@@@@@@@8                       ");
                Log.ColorInfo(color, "                                   ,8@@@@@@@@@B@@@@@@8                      ");
                Log.ColorInfo(color, "                                  :B@@@@X3hi8Bs;B@@@@@Ah,                   ");
                Log.ColorInfo(color, "             ,8i                  r@@@B:     1S ,M@@@@@@#8;                 ");
                Log.ColorInfo(color, "            1AB35.i:               X@@8 .   SGhr ,A@@@@@@@@S                ");
                Log.ColorInfo(color, "            1@h31MX8                18Hhh3i .i3r ,A@@@@@@@@@5               ");
                Log.ColorInfo(color, "            ;@&i,58r5                 rGSS:     :B@@@@@@@@@@A               ");
                Log.ColorInfo(color, "             1#i  . 9i                 hX.  .: .5@@@@@@@@@@@1               ");
                Log.ColorInfo(color, "              sG1,  ,G53s.              9#Xi;hS5 3B@@@@@@@B1                ");
                Log.ColorInfo(color, "               .h8h.,A@@@MXSs,           #@H1:    3ssSSX@1                  ");
                Log.ColorInfo(color, "               s ,@@@@@@@@@@@@Xhi,       r#@@X1s9M8    .GA981               ");
                Log.ColorInfo(color, "               ,. rS8H#@@@@@@@@@@#HG51;.  .h31i;9@r    .8@@@@BS;i;          ");
                Log.ColorInfo(color, "                .19AXXXAB@@@@@@@@@@@@@@#MHXG893hrX#XGGXM@@@@@@@@@@MS        ");
                Log.ColorInfo(color, "                s@@MM@@@hsX#@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@&,      ");
                Log.ColorInfo(color, "              :GB@#3G@@Brs ,1GM@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@B,     ");
                Log.ColorInfo(color, "            .hM@@@#@@#MX 51  r;iSGAM@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@8     ");
                Log.ColorInfo(color, "          :3B@@@@@@@@@@@&9@h :Gs   .;sSXH@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@:    ");
                Log.ColorInfo(color, "      s&HA#@@@@@@@@@@@@@@M89A;.8S.       ,r3@@@@@@@@@@@@@@@@@@@@@@@@@@@r    ");
                Log.ColorInfo(color, "   ,13B@@@@@@@@@@@@@@@@@@@5 5B3 ;.         ;@@@@@@@@@@@@@@@@@@@@@@@@@@@i    ");
                Log.ColorInfo(color, "  5#@@#&@@@@@@@@@@@@@@@@@@9  .39:          ;@@@@@@@@@@@@@@@@@@@@@@@@@@@;    ");
                Log.ColorInfo(color, "  9@@@X:MM@@@@@@@@@@@@@@@#;    ;31.         H@@@@@@@@@@@@@@@@@@@@@@@@@@:    ");
                Log.ColorInfo(color, "   SH#@B9.rM@@@@@@@@@@@@@B       :.         3@@@@@@@@@@@@@@@@@@@@@@@@@@5    ");
                Log.ColorInfo(color, "     ,:.   9@@@@@@@@@@@#HB5                 .M@@@@@@@@@@@@@@@@@@@@@@@@@B    ");
                Log.ColorInfo(color, "           ,ssirhSM@&1;i19911i,.             s@@@@@@@@@@@@@@@@@@@@@@@@@@S   ");
                Log.ColorInfo(color, "              ,,,rHAri1h1rh&@#353Sh:          8@@@@@@@@@@@@@@@@@@@@@@@@@#:  ");
                Log.ColorInfo(color, "            .A3hH@#5S553&@@#h   i:i9S          #@@@@@@@@@@@@@@@@@@@@@@@@@A.");
                Log.ColorInfo(color, "");
                Log.ColorInfo(color, "");
                Log.ColorInfo(color, "    又看源码，看你妹妹呀！");
                Log.Info(" ");


            }
        }
        #endregion


        #region public static【 Log、Warn、Error、StackTrace】
        #region Info
        public static void Info(string msg, params object[] args)
        {
            if ((Cfg.LogLevel & LoggerLevel.Info) == 0) return;

            msg = DecorateLog(string.Format(msg, args), Cfg.EnableTrace);
            Logger.Info(msg, RGuang.LogKit.Color.Gray);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        public static void Info(object obj)
        {
            if ((Cfg.LogLevel & LoggerLevel.Info) == 0) return;

            string msg = DecorateLog(obj.ToString(), Cfg.EnableTrace);
            Logger.Info(msg, RGuang.LogKit.Color.Gray);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        public static void ColorInfo(RGuang.LogKit.Color color, string msg, params object[] args)
        {
            if ((Cfg.LogLevel & LoggerLevel.Info) == 0) return;
            msg = DecorateLog(string.Format(msg, args), Cfg.EnableTrace);
            Logger.Info(msg, color);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        public static void ColorInfo(UnityEngine.Color color, string msg, params object[] args)
        {
            if ((Cfg.LogLevel & LoggerLevel.Info) == 0) return;
            msg = DecorateLog(string.Format(msg, args), Cfg.EnableTrace);
            Logger.Info(msg, color);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        public static void ColorInfo(System.ConsoleColor color, string msg, params object[] args)
        {
            if ((Cfg.LogLevel & LoggerLevel.Info) == 0) return;
            msg = DecorateLog(string.Format(msg, args), Cfg.EnableTrace);
            Logger.Info(msg, color);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        public static void ColorInfo(RGuang.LogKit.Color color, object obj)
        {
            if ((Cfg.LogLevel & LoggerLevel.Info) == 0) return;

            string msg = DecorateLog(obj.ToString(), Cfg.EnableTrace);
            Logger.Info(msg, color);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        public static void ColorInfo(UnityEngine.Color color, object obj)
        {
            if ((Cfg.LogLevel & LoggerLevel.Info) == 0) return;

            string msg = DecorateLog(obj.ToString(), Cfg.EnableTrace);
            Logger.Info(msg, color);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        public static void ColorInfo(System.ConsoleColor color, object obj)
        {
            if ((Cfg.LogLevel & LoggerLevel.Info) == 0) return;

            string msg = DecorateLog(obj.ToString(), Cfg.EnableTrace);
            Logger.Info(msg, color);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        #endregion

        #region Debug
        public static void Debug(string msg, params object[] args)
        {
            if ((Cfg.LogLevel & LoggerLevel.Debug) == 0) return;

            msg = DecorateLog(string.Format(msg, args), Cfg.EnableTrace);
            Logger.Debug(msg, RGuang.LogKit.Color.Gray);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        public static void Debug(object obj)
        {
            if ((Cfg.LogLevel & LoggerLevel.Debug) == 0) return;

            string msg = DecorateLog(obj.ToString(), Cfg.EnableTrace);
            Logger.Debug(msg, RGuang.LogKit.Color.Gray);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        public static void ColorDebug(RGuang.LogKit.Color color, string msg, params object[] args)
        {
            if ((Cfg.LogLevel & LoggerLevel.Debug) == 0) return;

            msg = DecorateLog(string.Format(msg, args), Cfg.EnableTrace);
            Logger.Debug(msg, color);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        public static void ColorDebug(UnityEngine.Color color, string msg, params object[] args)
        {
            if ((Cfg.LogLevel & LoggerLevel.Debug) == 0) return;

            msg = DecorateLog(string.Format(msg, args), Cfg.EnableTrace);
            Logger.Debug(msg, color);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        public static void ColorDebug(System.ConsoleColor color, string msg, params object[] args)
        {
            if ((Cfg.LogLevel & LoggerLevel.Debug) == 0) return;

            msg = DecorateLog(string.Format(msg, args), Cfg.EnableTrace);
            Logger.Debug(msg, color);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        public static void ColorDebug(RGuang.LogKit.Color color, object obj)
        {
            if ((Cfg.LogLevel & LoggerLevel.Debug) == 0) return;

            string msg = DecorateLog(obj.ToString(), Cfg.EnableTrace);
            Logger.Debug(msg, color);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        public static void ColorDebug(UnityEngine.Color color, object obj)
        {
            if ((Cfg.LogLevel & LoggerLevel.Debug) == 0) return;

            string msg = DecorateLog(obj.ToString(), Cfg.EnableTrace);
            Logger.Debug(msg, color);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        public static void ColorDebug(System.ConsoleColor color, object obj)
        {
            if ((Cfg.LogLevel & LoggerLevel.Debug) == 0) return;

            string msg = DecorateLog(obj.ToString(), Cfg.EnableTrace);
            Logger.Debug(msg, color);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        #endregion

        #region Warn
        public static void Warn(string msg, params object[] args)
        {
            if ((Cfg.LogLevel & LoggerLevel.Warn) == 0) return;

            msg = DecorateLog(string.Format(msg, args), Cfg.EnableTrace);
            Logger.Warn(msg);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        public static void Warn(object obj)
        {
            if ((Cfg.LogLevel & LoggerLevel.Warn) == 0) return;

            string msg = DecorateLog(obj.ToString(), Cfg.EnableTrace);
            Logger.Warn(msg);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        #endregion

        #region Error
        public static void Error(string msg, params object[] args)
        {
            if ((Cfg.LogLevel & LoggerLevel.Error) == 0) return;

            msg = DecorateLog(string.Format(msg, args), true);
            Logger.Error(msg);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        public static void Error(object obj)
        {
            if ((Cfg.LogLevel & LoggerLevel.Error) == 0) return;

            string msg = DecorateLog(obj.ToString(), true);
            Logger.Error(msg);
            if (Cfg.LoggerType.Equals(LoggerType.Console) && Cfg.EnableSave)
            {
                WriteToFile(msg);
            }
        }
        #endregion
        #endregion


        #region private static Tool

        /// <summary>
        /// 修饰日志
        /// </summary>
        /// <param name="msg">要修饰的内容</param>
        /// <param name="isTrace">是否显示堆栈【默认false不显示】</param>
        private static string DecorateLog(string msg, bool isTrace = false)
        {
            StringBuilder sb = new StringBuilder(Cfg.LogPrefix, 100);
            if (Cfg.EnableTime)
            {
                //时间格式   时：分：秒.毫秒
                sb.AppendFormat("{0} ", DateTime.UtcNow.ToLocalTime().ToString("HH:mm:ss.ffff"));
            }
            if (Cfg.EnableThreadID)
            {
                sb.AppendFormat("{0} ", GetThreadID());
            }
            sb.AppendFormat("{0} {1} ", Cfg.LogSeparate, msg);

            if (isTrace)
            {
                sb.AppendFormat(" \n\t堆栈:\n\t\t{0}", GetLogTrace());
            }

            return sb.ToString();
        }

        /// <summary>
        /// 获取线程ID
        /// </summary>
        /// <returns>返回当前线程ID</returns>
        private static string GetThreadID()
        {
            return string.Format("线程ID:{0}", Thread.CurrentThread.ManagedThreadId);
        }

        /// <summary>
        /// 获取堆栈信息
        /// </summary>
        /// <returns>返回堆栈信息</returns>
        private static string GetLogTrace()
        {
            StackTrace st = new StackTrace(3, true);
            string traceInfo = "";
            for (int i = 0; i < st.FrameCount; i++)
            {
                StackFrame tempSF = st.GetFrame(i);
                traceInfo += string.Format("脚本:{0} | 函数:{1} | 行数:{2}", tempSF.GetFileName(), tempSF.GetMethod(), tempSF.GetFileLineNumber());
            }
            return traceInfo;
        }

        /// <summary>
        /// 写日志内容到文件
        /// </summary>
        /// <param name="msg">要写的内容</param>
        private static void WriteToFile(string msg)
        {
            string prefix = DateTime.UtcNow.ToLocalTime().ToString("yyyy-MM-dd.HH@");
            string fileName = Cfg.LanguageCode + prefix + Cfg.SaveName;
            string path = Cfg.SavePath + fileName;

            WriteFileByFileWriter(path, msg + "\n", Encoding.UTF8, true);
        }

        /// <summary>
        /// 写入数据自动创建文件【用StreamWriter类写入】
        /// </summary>
        /// <param name="path">文件路径</param>
        /// <param name="context">数据</param>
        /// <param name="encoding"><编码/param>
        /// <param name="append">true追加写入数据，false覆盖原有数据</param>
        /// <param name="errorCallback">异常回调</param>
        private static void WriteFileByFileWriter(string path, string context, Encoding encoding, bool append)
        {

            if (File.Exists(path) == false)
            {
                var fs = File.Create(path);
                fs.Close();
                fs.Dispose();
            }

            try
            {
                //context += "\n";
                using (StreamWriter sr = new StreamWriter(path, append, encoding))
                {
                    sr.Write(context);
                    sr.Close();
                    sr.Dispose();
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }
        #endregion



    }
    #endregion


}
