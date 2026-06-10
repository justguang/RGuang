# LogKit - 日志工具

**命名空间：** `RGuang.LogKit`

功能丰富的日志系统，支持多级别日志、彩色输出、双模式、文件保存。

---

## 主要功能

### 日志方法
- `Log.Info()` - 信息日志
- `Log.ColorInfo()` - 彩色信息日志
- `Log.Debug()` - 调试日志
- `Log.ColorDebug()` - 彩色调试日志
- `Log.Warn()` - 警告日志
- `Log.Error()` - 错误日志

### 字符串扩展
- `.ColorInfo()` - 直接输出彩色日志
- `.BlueStr()`, `.RedStr()`, `.GreenStr()` 等 - 快捷颜色格式化

---

## 日志配置

```csharp
var cfg = new RGuang.LogKit.LogConfig();
cfg.logLevel = LoggerLevel.Info | LoggerLevel.Debug | LoggerLevel.Warn | LoggerLevel.Error;
cfg.loggerType = LoggerType.Unity;
cfg.enableTime = true;
cfg.enableSave = false;

RGuang.LogKit.Log.InitSetting(cfg);
```

### 配置项

| 配置项 | 说明 | 默认值 |
|--------|------|--------|
| `logLevel` | 日志等级(可多选) | Info \| Debug \| Warn \| Error |
| `loggerType` | 日志类型 | LoggerType.Unity |
| `logPrefix` | 前缀标记 | "#" |
| `enableTime` | 显示时间 | true |
| `enableThreadID` | 显示线程ID | false |
| `enableTrace` | 显示堆栈 | false |
| `enableSave` | 保存文件 | false |
| `savePath` | 保存路径 | Application.dataPath上级目录 |

### 日志等级
- `LoggerLevel.Info` - 普通信息
- `LoggerLevel.Debug` - 调试信息
- `LoggerLevel.Warn` - 警告信息
- `LoggerLevel.Error` - 错误信息

### 日志类型
- `LoggerType.Unity` - Unity控制台
- `LoggerType.Console` - 系统控制台

---

## 使用示例

### 基础用法

```csharp
// 初始化
var cfg = new RGuang.LogKit.LogConfig();
cfg.logLevel = LoggerLevel.Info | LoggerLevel.Debug | LoggerLevel.Warn | LoggerLevel.Error;
cfg.loggerType = LoggerType.Unity;
RGuang.LogKit.Log.InitSetting(cfg);

// 输出日志
RGuang.LogKit.Log.Info("hello world");
RGuang.LogKit.Log.Debug("debug message");
RGuang.LogKit.Log.Warn("warning message");
RGuang.LogKit.Log.Error("error message");
```

### 彩色日志

```csharp
// 方式1：ColorInfo
RGuang.LogKit.Log.ColorInfo(RGuang.LogKit.Color.Red, "红色消息");
RGuang.LogKit.Log.ColorInfo(UnityEngine.Color.blue, "蓝色消息");

// 方式2：字符串扩展
"红色消息".ColorInfo(RGuang.LogKit.Color.Red);
"蓝色消息".BlueStr().Info();
```

### Console模式

```csharp
var cfg = new RGuang.LogKit.LogConfig
{
    LogLevel = LoggerLevel.Info | LoggerLevel.Debug | LoggerLevel.Warn | LoggerLevel.Error,
    LoggerType = LoggerType.Console,
    EnableTime = true,
    EnableSave = true,
    SavePath = $"{AppDomain.CurrentDomain.BaseDirectory}RGuangLog\\"
};

RGuang.LogKit.Log.InitSetting(cfg);
RGuang.LogKit.Log.Info("Console模式日志");
```

---

## 支持的颜色

### 预定义颜色
- White, Gray, Black
- Red, Green, Blue, Yellow, Cyan, Magenta
- DarkRed, DarkGreen, DarkBlue, DarkYellow, DarkCyan, DarkMagenta, DarkGray

### 也支持
- `UnityEngine.Color`
- `System.ConsoleColor`

---

## 注意事项

1. **性能**：日志系统会产生GC，适用于调试阶段
2. **日志文件**：启用`enableSave`后保存到指定路径
3. **堆栈信息**：启用`enableTrace`会影响性能
4. **线程安全**：支持多线程环境

---

## 相关文件

- `LogController.cs` - 日志控制器
- `LogExtensionMethods.cs` - 扩展方法
- `LogScene.unity` - 测试场景

