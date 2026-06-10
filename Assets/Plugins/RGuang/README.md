## 简单的自用工具

### 📋 [日志工具 - LogKit](Scripts/LogKit/README.md)
提供功能丰富的日志系统，支持多级别日志、彩色输出、控制台/Unity双模式、日志文件保存等功能。

**主要功能：**
- 多级别日志：Info、Debug、Warn、Error
- 彩色日志输出
- 可配置日志前缀（时间、线程ID等）
- 支持日志文件保存
- Unity和Console双模式支持

---

### 📊 [Excel读表工具 - ExcelKit](Scripts/ExcelKit/README.md)
将Excel表格自动转换为Unity ScriptableObject资源的工具。

**支持类型：**
- 基础类型：数值(int/short/long)、布尔、字符串
- 复杂类型：枚举、数组
- 资源引用：预制体、贴图等Unity资源

**使用示例：**
查看 `Scripts/ExcelKit/Example` 目录中的示例代码

---

### 🛠️ [实用工具集 - Kit](Scripts/Kit/README.md)
包含多种常用工具类的集合。

**包含模块：**

#### 🔹 [对象池 - Pool](Scripts/Kit/Pool/)
- GameObjectPool：UnityEngine GaemObject对象池
- ReferencePool：引用对象池
- CollectionPool：集合对象池
- QueuePool：队列对象池
- SafeObjectPool：安全对象池

#### 🔹 [网络 - Net](Scripts/Kit/Net/)
- Async：异步网络操作
- IOCP：IO完成端口网络模型
- NetStater：网络状态管理

#### 🔹 [单例模式 - Singleton](Scripts/Kit/Singleton/)
- 普通单例：Singleton
- MonoBehaviour单例：MonoSingleton
- 持久化单例：PersistentMonoSingleton
- 可替换单例：ReplaceableMonoSingleton

#### 🔹 [计时器 - Timer](Scripts/Kit/Timer/)
- TickTimer：毫秒级精确定时器
- AsyncTimer：异步定时器
- FrameTimer：帧定时器
- 详细文档见：[Timer README](Scripts/Kit/Timer/README.md)

#### 🔹 [状态机 - FSM](Scripts/Kit/FSM/)
- 简易状态机实现

#### 🔹 [加密解密 - Cypto](Scripts/Kit/Cypto/)
- AES加密解密：AESKit
- RSA加密解密：RSAKit
- 哈希算法：HashKit（MD5、SHA等）

#### 🔹 [算法 - Algorithm](Scripts/Kit/Algorithm/)
- 排序算法：SortKit
- 搜索算法：SearchKit

#### 🔹 [贝塞尔曲线 - Bezier](Scripts/Kit/Bezier/)
- 贝塞尔曲线计算工具

#### 🔹 [其他工具](Scripts/Kit/)
- **Copy**：对象复制工具
- **File**：文件读写操作
- **Path**：路径处理
- **Math**：数学工具
- **Random**：随机数生成
- **Collection**：集合扩展
- **Delegate**：委托工具
- **Operation**：操作工具
- **Name Generator**：名字生成器

---

## 🏠 主页
[Gitee: https://gitee.com/justguang](https://gitee.com/justguang)

---

## 📦 导入Unity方式

### 方式一：UnityPackage（推荐）
下载发行版RGuang中的unitypackage导入到项目中

### 方式二：Git URL安装
需要支持 git 包路径查询参数的 Unity 版本（Unity >= 2019.3.4f1，Unity >= 2020.1a21）。

在Unity包管理器中添加：
```
https://gitee.com/justguang/RGuang.git?path=Assets/Plugins/RGuang
```

### 方式三：修改manifest.json
在 `Packages/manifest.json` 的 dependencies 中添加：
```json
{
  "dependencies": {
    "com.justguang.rguang": "https://gitee.com/justguang/RGuang.git?path=Assets/Plugins/RGuang"
  }
}
```

