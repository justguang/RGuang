# Pool - 对象池系统

**命名空间：** `RGuang.Kit`

高性能对象池解决方案，减少GC压力，提升性能。

---

## 对象池类型

| 类型 | 适用场景 |
|------|---------|
| **GameObjectPool** | Unity GameObject管理 |
| **ReferencePool** | 引用对象复用 |
| **CollectionPool** | 集合对象复用 |
| **QueuePool** | 队列对象管理 |
| **SafeObjectPool** | 多线程环境 |
| **SimpleObjectPool** | 轻量级场景 |

---

## GameObjectPool - 游戏对象池

基于Unity的可视化游戏对象池组件。

### 配置参数

| 参数 | 说明 | 默认值 |
|------|------|--------|
| `Prefab` | 预制体引用 | - |
| `ConfigCapacity` | 容量(3~1000) | 30 |
| `EnableAutoReleaseIdle` | 自动释放闲置 | false |
| `ReleaseIdleInterval` | 释放间隔(秒) | 600 |

### 使用示例

```csharp
// Inspector配置方式（推荐）
public class BulletManager : MonoBehaviour
{
    [SerializeField] private GameObjectPool bulletPool;
    
    void Shoot()
    {
        GameObject bullet = bulletPool.Spawn();
        bullet.transform.position = transform.position;
        
        StartCoroutine(Recycle(bullet, 3f));
    }
    
    System.Collections.IEnumerator Recycle(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        bulletPool.UnSpawn(obj);
    }
}
```

```csharp
// 代码初始化
void Start()
{
    GameObject poolObj = new GameObject("BulletPool");
    var pool = poolObj.AddComponent<GameObjectPool>();
    
    GameObject prefab = Resources.Load<GameObject>("Prefabs/Bullet");
    pool.InitPool(prefab, "BulletPool", 50, true, 300);
    
    GameObject bullet = pool.Spawn();
    pool.UnSpawn(bullet);
}
```

### 主要方法

- `InitPool()` - 初始化对象池
- `Spawn()` - 获取对象
- `UnSpawn()` - 回收对象
- `DisposePool()` - 销毁对象池

---

## ReferencePool - 引用对象池

基于接口的引用对象池。

### 使用示例

```csharp
// 定义引用类
public class PlayerData : IReference
{
    public int Id { get; set; }
    public string Name { get; set; }
    
    public void ClearReference()
    {
        Id = 0;
        Name = null;
    }
}

// 使用引用池
PlayerData player = ReferencePool.Allocate<PlayerData>();
player.Id = 1;
player.Name = "Player1";

ReferencePool.Release(player);
```

### 主要方法

- `Allocate<T>()` - 获取引用对象
- `Release()` - 回收引用对象
- `ClearAllPool()` - 清理所有池

---

## CollectionPool - 集合对象池

支持6种集合类型。

### 使用示例

```csharp
// List
List<int> list = CollectionPool.GetList<int>(10);
list.Add(1);
CollectionPool.ReleaseList(list);

// Dictionary
var dict = CollectionPool.GetDictionary<string, int>();
dict["key"] = 100;
CollectionPool.ReleaseDictionary(dict);

// HashSet
var set = CollectionPool.GetHashSet<int>();
set.Add(1);
CollectionPool.ReleaseHashSet(set);

// Queue/Stack/LinkedList同理
```

### 完整流程

```csharp
List<int> filtered = CollectionPool.GetList<int>();
try
{
    // 使用filtered...
}
finally
{
    CollectionPool.ReleaseList(filtered);
}
```

---

## 其他对象池

### QueuePool

```csharp
var pool = new QueuePool<MyObject>(() => new MyObject(), 20);
MyObject obj = pool.Dequeue();
pool.Enqueue(obj);
```

### SafeObjectPool

```csharp
var safePool = new SafeObjectPool<MyObject>(() => new MyObject(), 50);
var obj = safePool.Allocate();
safePool.Release(obj);
```

### SimpleObjectPool

```csharp
var simplePool = new SimpleObjectPool<MyObject>(
    () => new MyObject(),
    obj => obj.Reset(),
    30
);
var obj = simplePool.Get();
simplePool.Return(obj);
```

---

## 最佳实践

### 1. 选择合适的对象池

- Unity GameObject → GameObjectPool
- 业务对象 → ReferencePool  
- 临时集合 → CollectionPool
- 多线程 → SafeObjectPool

### 2. 及时回收

```csharp
var obj = ReferencePool.Allocate<MyClass>();
try
{
    // 使用对象
}
finally
{
    ReferencePool.Release(obj);
}
```

### 3. 合理设置容量

```csharp
// 高频使用：大容量
bulletPool.InitPool(prefab, "Bullet", 200, true, 300);

// 低频使用：小容量
effectPool.InitPool(prefab, "Effect", 30, true, 600);
```

---

## 注意事项

1. **对象状态重置**：回收前必须重置对象状态
2. **及时回收**：使用后务必回收，避免内存泄漏
3. **容量规划**：根据实际需求设置容量
4. **线程安全**：非线程安全的池不要在多线程使用
5. **容量限制**：CollectionPool会丢弃容量>1024的集合

---

## 相关文件

- `GameObjectPool.cs` - 游戏对象池
- `ReferencePool.cs` - 引用对象池
- `CollectionPool.cs` - 集合对象池
- `QueuePool.cs` - 队列对象池
- `SafeObjectPool.cs` - 安全对象池
- `SimpleObjectPool.cs` - 简单对象池
- `IPoolable.cs` - 可池化对象接口
