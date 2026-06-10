# Timer - 任务定时器工具

**命名空间：** `RGuang.Kit`

基于ConcurrentDictionary管理的定时任务系统。

---

## 定时器类型

| 类型 | 驱动方式 | 特点 |
|------|---------|------|
| **TickTimer** | 后台线程 | 毫秒级精度 |
| **AsyncTimer** | 线程池 | async/await支持 |
| **FrameTimer** | Unity Update | 帧级精度 |

---

## TickTimer - 毫秒级定时器

后台线程轮询执行的高精度定时器。

### 使用示例

```csharp
var tickTimer = new TickTimer();

// 添加任务 - 延迟1000ms后执行
int taskId = tickTimer.AddTask(1000, (tid) => {
    Debug.Log("任务执行");
});

// 删除任务
tickTimer.DelTask(taskId);

// 重置
tickTimer.Reset();
```

### 主要方法

- `AddTask(delay, callback, cancelCallback, count)` - 添加任务
- `DelTask(tid)` - 删除任务
- `Reset()` - 重置定时器

### 参数说明

- `delay`: 延迟时间（毫秒）
- `callback`: 任务回调 `Action<int>`
- `cancelCallback`: 取消回调 `Action<int>`（可选）
- `count`: 执行次数（默认1，-1无限循环）

---

## AsyncTimer - 异步定时器

运行在线程池中的异步定时器。

### 使用示例

```csharp
var asyncTimer = new AsyncTimer();

// 添加异步任务
int taskId = asyncTimer.AddTask(2000, (tid) => {
    Debug.Log("2秒后执行");
}, null, 1);

// 删除任务
asyncTimer.DelTask(taskId);
```

---

## FrameTimer - 帧定时器

基于Unity帧循环的定时器。

### 使用示例

```csharp
public class FrameTimerExample : MonoBehaviour
{
    private FrameTimer frameTimer;
    
    void Start()
    {
        frameTimer = new FrameTimer();
        
        // 60帧后执行
        int taskId = frameTimer.AddTask(60, (tid) => {
            Debug.Log("60帧后执行");
        });
    }
    
    void Update()
    {
        // 必须在Update中驱动
        frameTimer.HandleTask();
    }
    
    void OnDestroy()
    {
        frameTimer?.Reset();
    }
}
```

### 主要方法

- `AddTask(frameDelay, callback, cancelCallback, count)` - 添加任务
- `DelTask(tid)` - 删除任务
- `HandleTask()` - 驱动定时器（需在Update调用）
- `Reset()` - 重置

---

## RTimer - 基类

所有定时器的抽象基类。

### 统一接口

```csharp
// 所有定时器都继承自RTimer
RTimer timer = new TickTimer();
// 或
RTimer timer = new AsyncTimer();
// 或
RTimer timer = new FrameTimer();

// 统一的使用方式
int tid = timer.AddTask(1000, Callback);
timer.DelTask(tid);
timer.Reset();
```

---

## TimeKit - 时间工具

### 使用示例

```csharp
// 获取当前时间戳
long timestamp = TimeKit.CurrentTimestamp();

// 时间戳转DateTime
DateTime dt = TimeKit.TimestampToDateTime(timestamp);

// 格式化时间
string timeStr = TimeKit.FormatTime(seconds);
```

---

## 最佳实践

### 1. 选择合适的定时器

```csharp
// 高频任务 → TickTimer
var timer = new TickTimer();

// 异步流程 → AsyncTimer
var timer = new AsyncTimer();

// 帧相关 → FrameTimer
var timer = new FrameTimer();
```

### 2. 及时清理

```csharp
// 保存任务ID
int taskId = timer.AddTask(1000, Callback);

// 不需要时删除
timer.DelTask(taskId);

// 不再使用时重置
timer.Reset();
```

### 3. 线程安全注意

TickTimer和AsyncTimer的回调可能在子线程执行，访问Unity API需切换到主线程。

---

## 注意事项

1. **FrameTimer必须调用HandleTask()**：在Update中驱动
2. **及时删除任务**：避免内存泄漏
3. **线程安全**：子线程回调中不要直接调用Unity API
4. **资源释放**：不再使用时调用Reset()

---

## 相关文件

- `TickTimer.cs` - 毫秒级定时器
- `AsyncTimer.cs` - 异步定时器
- `FrameTimer.cs` - 帧定时器
- `RTimer.cs` - 定时器基类
- `TimeKit.cs` - 时间工具
