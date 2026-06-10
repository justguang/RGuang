# ExcelKit - Excel表导入工具

将Excel表格转换为Unity ScriptableObject资源的工具。

---

## 主要特性

- 自动将Excel数据转换为ScriptableObject资源
- 支持多种数据类型（数值、字符串、布尔、枚举）
- 支持数组类型
- 支持Unity资源引用（预制体、贴图等）
- 提供Editor工具简化操作

---

## 支持的数据类型

### 基础类型
- `int`, `short`, `long`, `float`, `double`
- `bool`
- `string`
- 自定义枚举

### 复杂类型
- 数组：`int[]`, `string[]`, `EnumType[]` 等

### Unity资源引用
- `GameObject` - 预制体
- `Texture2D`, `Sprite` - 贴图
- 其他Unity资源

---

## 快速开始

### 步骤1：定义数据结构

```csharp
using UnityEngine;
using RGuang.ExcelKit;

[ExcelAsset("ConfigItems", "Sheet1")]
public class SO_ExcelExample : ScriptableObject
{
    public int ID;
    public string Name;
    public float Value;
    public bool IsActive;
}
```

**注意：** 字段名需要与Excel列名一致（大小写不敏感）

### 步骤2：准备Excel文件

创建 `ConfigItems.xlsx`，第一行为列名：

| ID | Name | Value | IsActive |
|----|------|-------|----------|
| 1  | Item1 | 100.5 | true     |
| 2  | Item2 | 200.3 | false    |

### 步骤3：生成资源

在Unity编辑器中使用ExcelKit工具导入Excel，自动生成ScriptableObject资源。

---

## 使用示例

### 数组类型

```csharp
[ExcelAsset("ConfigItems", "Sheet1")]
public class SO_ExcelArray : ScriptableObject
{
    public int ID;
    public string[] Tags;      // 字符串数组
    public int[] Values;       // 整数数组
}
```

Excel中数组用逗号分隔：`"tag1,tag2,tag3"`

### 预制体引用

```csharp
[ExcelAsset("ConfigItems", "Sheet1")]
public class SO_PrefabRef : ScriptableObject
{
    public int ID;
    public GameObject Prefab;  // 预制体引用
}
```

Excel中填写Resources路径：`Prefabs/Items/Sword`

### 贴图引用

```csharp
[ExcelAsset("ConfigItems", "Sheet1")]
public class SO_TextureRef : ScriptableObject
{
    public int ID;
    public Texture2D Icon;     // 贴图引用
}
```

### 完整物品数据

```csharp
[ExcelAsset("ConfigItems", "Sheet1")]
public class SO_ItemData : ScriptableObject
{
    public int ID;
    public string Name;
    public ItemType Type;      // 枚举
    public int Price;
    public string Description;
    public Sprite Icon;
    public GameObject Prefab;
    public string[] Effects;   // 效果数组
}
```

---

## Excel格式要求

### 文件命名
- Excel文件名需与 `[ExcelAsset("文件名", ...)]` 中的名称一致

### 表格结构
- **第一行**：列名（对应代码字段名）
- **第二行起**：数据行
- 默认使用第一个Sheet

### 数据类型映射

| Excel内容 | C#类型 | 说明 |
|-----------|--------|------|
| 数字 | int/float/double等 | 自动转换 |
| TRUE/FALSE | bool | 不区分大小写 |
| 文本 | string | 直接读取 |
| 枚举值 | Enum | 需与定义匹配 |
| 资源路径 | GameObject/Texture2D等 | Resources路径 |
| 逗号分隔 | Array | "value1,value2" |

---

## 核心API

### ExcelAssetAttribute

标记ScriptableObject类：

```csharp
[ExcelAsset(excelName, excelSheet, saveDataPath, fieldStartRow, fieldStartColumn, hideFlags, enableLog)]
public class YourDataClass : ScriptableObject { }
```

**参数说明：**
- `excelName` - Excel文件名（不含扩展名）
- `excelSheet` - Sheet名称
- `saveDataPath` - 保存路径（可选，默认同Excel路径）
- `fieldStartRow` - 字段起始行（默认0）
- `fieldStartColumn` - 字段起始列（默认1）
- `hideFlags` - HideFlags（默认NotEditable）
- `enableLog` - 启用日志（默认false）

### ExcelAsset2AssetsAttribute

用于资源引用的高级特性：

```csharp
[ExcelAsset2Assets("ConfigItems", "Sheet1")]
public class SO_AssetRef : ScriptableObject
{
    [AssetDir]           // 资源文件夹
    public string Dir;
    
    [AssetNameWithExtension]  // 资源名带后缀
    public string AssetName;
    
    [AssetReference]     // 资源引用
    public GameObject Prefab;
}
```

---

## 最佳实践

1. **数据验证**：确保Excel数据格式正确
2. **资源路径**：使用相对路径，建议Resources文件夹
3. **枚举值**：确保Excel值与代码定义一致
4. **数组格式**：使用英文逗号分隔
5. **备份Excel**：定期备份源文件

---

## 注意事项

1. Excel文件需在Unity可访问路径下
2. 资源路径相对于Resources文件夹
3. 修改Excel后需重新导入
4. 字段名与Excel列名需一致（大小写不敏感）
5. 数组元素用英文逗号分隔

---

## 相关资源

- 示例代码：`ExcelKit/Example/` 目录
- 示例Excel：`ConfigItems.xlsx`
