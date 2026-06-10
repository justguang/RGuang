# Kit - 实用工具集

**命名空间：** `RGuang.Kit`

常用的Unity开发工具集合。

---

## 工具模块

### [对象池 - Pool](Pool/)
高性能对象池解决方案。

- **GameObjectPool** - GameObject管理
- **ReferencePool** - 引用对象池
- **CollectionPool** - 集合对象池
- **QueuePool/SafeObjectPool/SimpleObjectPool** - 其他对象池

详见：[Pool README](Pool/README.md)

---

### [网络 - Net](Net/)
网络通信工具。

- **Async/** - 异步网络操作
- **IOCP/** - IO完成端口模型
- **NetStater/** - 网络状态管理

---

### [单例 - Singleton](Singleton/)
多种单例模式实现。

- **Singleton<T>** - 普通C#单例
- **MonoSingleton<T>** - MonoBehaviour单例
- **PersistentMonoSingleton<T>** - 持久化单例
- **ReplaceableMonoSingleton<T>** - 可替换单例

```csharp
// 使用示例
public class GameManager : Singleton<GameManager> { }
public class UIManager : MonoSingleton<UIManager> { }
```

---

### [计时器 - Timer](Timer/)
定时任务管理工具。

- **TickTimer** - 毫秒级定时器
- **AsyncTimer** - 异步定时器
- **FrameTimer** - 帧定时器
- **TimeKit** - 时间工具

详见：[Timer README](Timer/README.md)

---

### [状态机 - FSM](FSM/)
简易有限状态机。

```csharp
// 文件：FSMKit.cs
// 支持状态定义、转换、进入/退出回调
```

---

### [加密解密 - Cypto](Cypto/)
常用加密算法。

- **AESKit** - AES加密解密（CBC模式）
- **RSAKit** - RSA加密解密
- **HashKit** - MD5/SHA系列哈希

```csharp
// AES加密（字节数组）
byte[] encrypted = AESKit.Encrypt(data, key, iv);
byte[] decrypted = AESKit.Decrypt(encrypted, key, iv);

// MD5哈希（文件）
string hash = await HashKit.GetFileHashByMD5(filePath);
```

---

### [算法 - Algorithm](Algorithm/)
常用算法实现。

- **SortKit** - 排序算法（冒泡、选择、插入、快速、归并等）
- **SearchKit** - 搜索算法（二分查找、线性查找）

```csharp
// 快速排序
int[] array = {5, 3, 8, 1, 9};
SortKit.QuickSort(array);

// 二分查找
int index = SearchKit.BinarySearch(sortedArray, target);
```

---

### [贝塞尔曲线 - Bezier](Bezier/)
贝塞尔曲线计算。

- 二次/三次贝塞尔曲线
- 曲线插值和路径采样

---

### 其他工具

| 模块 | 功能 |
|------|------|
| **File** | 文件读写操作 |
| **Path** | 路径处理 |
| **Math** | 数学计算（向量、角度、插值） |
| **Random** | 随机数生成 |
| **Collection** | 集合扩展方法 |
| **Delegate** | 委托工具 |
| **Copy** | 对象复制 |
| **Operation** | 通用操作 |

---

## 使用建议

1. **对象池**：频繁创建销毁的对象优先使用对象池
2. **单例**：全局管理器使用单例模式
3. **计时器**：根据精度需求选择合适的定时器
4. **加密**：敏感数据使用AES或RSA加密

---

## 注意事项

1. 部分工具会产生GC，发布版本需注意优化
2. 线程安全的工具已标注，非线程安全工具避免多线程使用
3. 加密密钥请妥善保管，不要硬编码在代码中
4. 对象池使用后记得正确释放资源

---

## 相关链接

- [Timer详细文档](Timer/README.md)
- [Pool对象池详解](Pool/README.md)
- [主README](../../README.md)
