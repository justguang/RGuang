#	Log日志工具
	namespace RGuang.LogKit

### ---		func:	---
	Log.Info
	Log.ColorInfo
	Log.Debug
	Log.ColorDebug
	Log.Warn
	Log.Error


### ---		LogConfig	---
	日志配置：
	//日志启用等级(可多选)
    logLevel = LoggerLevel.|Info|Debug|Warn|Error
	
	//日志类型(Unity | Console)
    cfg.loggerType = LoggerType.Unity、LoggerType.Console
	
	//日志信息前缀 - 前缀标记字符
	logPrefix = "#"
	
	//日志信息前缀 - True显示打印时间
	enableTime = true/false
	
	//日志信息前缀 - True显示线程ID
	enableThreadID = true/false
	
	//日志信息前缀 - 与日志具体内容间隔符号
    logSeparate = ">>" 
	
	//True显示堆栈信息
	enableTrace = true/false
	
	//True保存日志文件
	enableSave = true/false
	
	//日志文件保存路径
	SavePath = AppDomain.CurrentDomain.BaseDirectory | Directory.GetParent(UnityEngine.Application.dataPath).ToString()



### ---		Example For Console	---
	RGuang.LogKit.LogConfig cfg = new RGuang.LogKit.LogConfig
	{
		LogLevel = RGuang.LogKit.LoggerLevel.Info | LoggerLevel.Debug | LoggerLevel.Warn | LoggerLevel.Error,
		LoggerType = LoggerType.Console,

		LogPrefix = "#",
		EnableTime = true,
		EnableThreadID = true,
		LogSeparate = ">>",

		EnableTrace = false,
		EnableSave = true,
		SavePath = string.Format("{0}RGuangLog\\", AppDomain.CurrentDomain.BaseDirectory),
	};
	
	
	RGuang.LogKit.Log.InitSetting(cfg);
	RGuang.LogKit.Log.ColorInfo(ColorLog.Cyan, cfg.ToString());
	
	RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Gray, " 日志已启用 [Info] 等级 ");
	RGuang.LogKit.Log.ColorDebug(RGuang.LogKit.Color.Gray, " 日志已启用 [Debug] 等级 ");
	RGuang.LogKit.Log.Warn(" 日志已启用 [Warn] 等级 ");
	RGuang.LogKit.Log.Error(" 日志已启用 [Error] 等级 ");
	RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Gray, "---------------- 分割线 ----------------------------");
    RGuang.LogKit.Log.Info("hello world");


###	--- 	Example For Unity [2021.3 OR NEWER]  ---
    RGuang.LogKit.LogConfig cfg = new LogConfig();
    cfg.logLevel = LoggerLevel.Info | LoggerLevel.Debug | LoggerLevel.Warn | LoggerLevel.Error;
    cfg.loggerType = LoggerType.Unity;
    cfg.logPrefix = "#";
    cfg.enableTime = true;
    cfg.enableThreadID = true;
    cfg.logSeparate = ">";
	
    cfg.enableTrace = false;
    cfg.enableSave = true;

	RGuang.LogKit.Log.InitSetting(cfg);


	RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Gray, $" ↓↓↓RGuang.Info 日志初始化Start↓↓↓ 时间=>{DateTime.Now.ToString("yyyy-MM-dd.HH")}");
	RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Cyan, cfg.ToString());

	RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Gray, " 日志已启用 [Info] 等级 ");
	RGuang.LogKit.Log.ColorDebug(RGuang.LogKit.Color.Gray, " 日志已启用 [Debug] 等级 ");
	RGuang.LogKit.Log.Warn(" 日志已启用 [Warn] 等级 ");
	RGuang.LogKit.Log.Error(" 日志已启用 [Error] 等级 ");
	RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Gray, "---------------- 分割线 ----------------------------");


	RGuang.LogKit.Log.TestPrint_Miku(Color.DarkCyan);
	RGuang.LogKit.Log.TestPrint_Doge2(Color.DarkYellow);
	RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Gray, "---------------- 分割线 ----------------------------");


	RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.White, " -- 白 --");
	RGuang.LogKit.Log.Info(RGuang.LogKit.Color.Gray.Format("-- 灰 --"));
	RGuang.LogKit.Log.Info(RGuang.LogKit.Color.Format("-- 黑 --", RGuang.LogKit.Color.Black));
	RGuang.LogKit.Log.Info(RGuang.LogKit.Color.Format("-- 红 --", UnityEngine.Color.red));
	RGuang.LogKit.Log.Info(RGuang.LogKit.Color.Format("-- 绿 --", System.ConsoleColor.Green));
	RGuang.LogKit.Log.Info("-- 蓝 --".BlueStr());
	RGuang.LogKit.Log.Info("-- 黄 --".ColorStr(UnityEngine.Color.yellow));
	RGuang.LogKit.Log.Info("-- 青 --".CyanStr());
	RGuang.LogKit.Log.Info("-- 紫 --".ColorStr(RGuang.LogKit.Color.Magenta));
	RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Gray, "----------------" + "分割线".RedStr() + "----------------------------");
	"-- 暗灰 --".ColorInfo(RGuang.LogKit.Color.DarkGray);
	RGuang.LogKit.Log.Info("-- 暗红 --".DarkRedStr());
	RGuang.LogKit.Log.Info("-- 暗绿 --".ColorStr(System.ConsoleColor.DarkGreen));
	RGuang.LogKit.Log.Info("-- 暗蓝 --".DarkBlueStr());
	RGuang.LogKit.Log.Info(RGuang.LogKit.Color.DarkYellow.Format("-- 暗黄 --"));
	RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.DarkCyan, "-- 暗青 --");
	RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.DarkMagenta, "-- 暗紫 --");
	RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Gray, $" ↑↑↑ RGuang.Info 日志初始化End↑↑↑  时间=>{DateTime.Now.ToString("yyyy-MM-dd.HH")}");
	









