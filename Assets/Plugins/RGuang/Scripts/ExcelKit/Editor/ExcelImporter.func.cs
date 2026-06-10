#if UNITY_EDITOR

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using NPOI.SS.UserModel;
using UnityEditor;
using UnityEngine;
using static RGuang.ExcelKit.ExcelAsset2AssetsAttribute;

namespace RGuang.ExcelKit
{
    public partial class ExcelImporter
    {
        private static void ImportExcel(IWorkbook book, ExcelAssetInfo info, string excelPath)
        {
            string assetName = info.AssetType.Name + ".asset";
            if (string.IsNullOrEmpty(info.Attribute.SaveDataPath))
            {
                int idx = excelPath.LastIndexOf("/");
                info.Attribute.SaveDataPath = excelPath.Substring(0, idx);//直接修改保存路径，不在申请新内存。
            }

            if (info.Attribute.SaveDataPath.StartsWith("Assets/") == false)
            {
                //默认保存在Assets下
                info.Attribute.SaveDataPath = "Assets/";
            }

            string assetPath = Path.Combine(info.Attribute.SaveDataPath, assetName);

            UnityEngine.Object asset = LoadOrCreateAsset(assetPath, info.AssetType);
            asset.hideFlags = info.Attribute.HideFlags;

            var assetFields = info.AssetType.GetFields();
            if (assetFields == null || assetFields.Length == 0) return;


            ISheet sheet = book.GetSheet(info.Attribute.ExcelSheetName);
            if (info.Attribute.ExcelSheetName.Equals("资源配置_数组"))
            {

            }
            if (sheet == null)
            {
                if (info.Attribute.LogOnImport)
                {
                    Debug.LogWarning($"在[{info.Attribute.ExcelName}]表中没有找到[{info.Attribute.ExcelSheetName}]页的数据.");
                }
                return;
            }

            FieldInfo dataField = assetFields[0];
            Type fieldType = dataField.FieldType;
            if (!fieldType.IsGenericType || (fieldType.GetGenericTypeDefinition() != typeof(List<>)))
            {
                if (info.Attribute.LogOnImport)
                {
                    Debug.LogWarning($"{info.AssetType} 字段中没有指定存储数据的类型=>List<>。");
                }
                return;
            }

            Type[] types = fieldType.GetGenericArguments();
            Type entityType = types[0];

            object entities = GetEntityListFromSheet(sheet, entityType, info);
            dataField.SetValue(asset, entities);

            if (info.Attribute is ExcelAsset2AssetsAttribute)
            {
                AddReference_Assets(asset);
            }

            if (info.Attribute.LogOnImport)
            {
                Debug.Log($"从 [{excelPath}] 表中 [{info.Attribute.ExcelSheetName}]页 成功导入数据,数据保存在 [{AssetDatabase.GetAssetPath(asset)}] ");
            }

            EditorUtility.SetDirty(asset);
        }


        /// <summary> 创建UnityEngine ScriptableObject资源 </summary>
        private static UnityEngine.Object LoadOrCreateAsset(string assetPath, Type assetType)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(assetPath));

            var asset = AssetDatabase.LoadAssetAtPath(assetPath, assetType);

            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance(assetType.Name);
                AssetDatabase.CreateAsset((ScriptableObject)asset, assetPath);
                //asset.hideFlags = HideFlags.NotEditable;
            }

            ScriptableObject so = asset as ScriptableObject;


            return so;
        }



        /// <summary> 开始解析入口 </summary>
        private static object GetEntityListFromSheet(ISheet sheet, Type entityType, ExcelAssetInfo excelAssetInfo)
        {
            List<(int, string)> excelColumnNames = GetFieldNamesFromSheet(sheet, excelAssetInfo.Attribute.FieldStartRow, excelAssetInfo.Attribute.FieldStartColumn);
            if (excelColumnNames == null)
            {
                return null;
            }

            Type listType = typeof(List<>).MakeGenericType(entityType);
            MethodInfo listAddMethod = listType.GetMethod("Add", new Type[] { entityType });
            object list = Activator.CreateInstance(listType);

            // row of index 0 is header

            int contextIdx = excelAssetInfo.Attribute.FieldStartColumn;
            for (int i = excelAssetInfo.Attribute.FieldStartRow + 1; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null) continue;

                ICell entryCell = row.GetCell(0);
                // skip comment row
                if (entryCell != null && entryCell.CellType == CellType.String && entryCell.StringCellValue.StartsWith("#")) continue;

                ICell c1 = row.GetCell(contextIdx);
                if (c1 == null) continue;

                var entity = CreateEntityFromRow(row, excelColumnNames, entityType, sheet.SheetName);

                listAddMethod.Invoke(list, new object[] { entity });

            }
            return list;
        }


        /// <summary> 读取Excel中的字段名 </summary>
        private static List<ValueTuple<int, string>> GetFieldNamesFromSheet(ISheet sheet, int fieldStartRow, int fieldStartColumn)
        {
            IRow headerRow = sheet.GetRow(fieldStartRow);

            if (headerRow == null)
            {
                UnityEngine.Debug.LogError($"读取《{sheet.SheetName}》页的数据字段错误，[{fieldStartRow}]行[{fieldStartColumn}]列无数据字段， 请确认字段开始的行列.");
                return null;
            }

            var fieldNames = new List<ValueTuple<int, string>>();
            for (int i = fieldStartColumn; i < headerRow.LastCellNum; i++)
            {
                var cell = headerRow.GetCell(i);
                if (cell == null || cell.CellType == CellType.Blank) continue;
                fieldNames.Add((i, cell.StringCellValue));
            }
            return fieldNames;
        }


        /// <summary> 创建对象 </summary>
        private static object CreateEntityFromRow(IRow row, List<ValueTuple<int, string>> fieldNames, Type entityType, string sheetName)
        {
            var entity = Activator.CreateInstance(entityType);

            for (int fieldIdx = 0; fieldIdx < fieldNames.Count; fieldIdx++)
            {
                FieldInfo entityField = entityType.GetField(fieldNames[fieldIdx].Item2, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (entityField == null) continue;


                //if (!entityField.IsPublic)
                //{
                //    if (entityField.GetCustomAttributes(typeof(SerializeField), false).Length == 0) continue;
                //}

                ICell cell = row.GetCell(fieldNames[fieldIdx].Item1);
                if (cell == null) continue;

                try
                {
                    // object fieldValue = CellToFieldObject(cell, entityField);
                    object fieldValue = Cell2FieldObject(cell, entityField);
                    entityField.SetValue(entity, fieldValue);
                }
                catch (Exception e)
                {
                    throw e;
                }
            }



            return entity;
        }


        /// <summary> 数据类型解析 - 基于FieldInfo类型 </summary>
        private static object Cell2FieldObject(ICell cell, FieldInfo fieldInfo, bool isFormulaEvalute = false)
        {
            // 跳过公式单元格
            if (cell == null || cell.CellType == CellType.Formula)
            {
                return null;
            }

            var fieldType = fieldInfo.FieldType;

            try
            {
                // 获取单元格的值
                object cellValue = GetCellValue(cell);

                // 数组类型
                if (fieldType.IsArray)
                {
                    return ConvertStringToArray(cellValue?.ToString(), fieldType.GetElementType());
                }

                // 枚举类型
                if (fieldType.IsEnum)
                {
                    string stringValue = cellValue?.ToString();
                    if (string.IsNullOrEmpty(stringValue))
                    {
                        return Enum.ToObject(fieldType, 0);
                    }

                    if (Enum.TryParse(fieldType, stringValue, out var enumResult))
                    {
                        return enumResult;
                    }

                    throw new Exception($"无法将 '{stringValue}' 转换为枚举类型 {fieldType.Name}");
                }

                // 布尔类型
                if (fieldType == typeof(bool))
                {
                    return ConvertToBool(cellValue);
                }

                // 字符串类型
                if (fieldType == typeof(string))
                {
                    return cellValue?.ToString() ?? string.Empty;
                }

                // 数值类型
                if (fieldType == typeof(int))
                {
                    return ConvertToInt(cellValue);
                }

                if (fieldType == typeof(short))
                {
                    return ConvertToShort(cellValue);
                }

                if (fieldType == typeof(long))
                {
                    return ConvertToLong(cellValue);
                }

                if (fieldType == typeof(float))
                {
                    return ConvertToFloat(cellValue);
                }

                if (fieldType == typeof(double))
                {
                    return ConvertToDouble(cellValue);
                }

                // 其他引用类型或未知类型
                if (fieldType.IsValueType)
                {
                    return Activator.CreateInstance(fieldType);
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"字段 '{fieldInfo.Name}' (类型: {fieldType.Name}) 数据转换失败: {ex.Message}", ex);
            }
        }

        /// <summary> 获取单元格的值 </summary>
        private static object GetCellValue(ICell cell)
        {
            switch (cell.CellType)
            {
                case CellType.String:
                    return cell.StringCellValue;
                case CellType.Boolean:
                    return cell.BooleanCellValue;
                case CellType.Numeric:
                    return cell.NumericCellValue;
                case CellType.Blank:
                    return null;
                default:
                    return null;
            }
        }

        /// <summary> 转换为布尔值 </summary>
        private static bool ConvertToBool(object value)
        {
            if (value == null) return false;

            if (value is bool b) return b;
            if (value is double d) return d != 0;
            if (value is int i) return i != 0;

            string str = value.ToString().ToLowerInvariant();
            if (str == "true" || str == "1" || str == "yes" || str == "是") return true;
            if (str == "false" || str == "0" || str == "no" || str == "否") return false;

            if (bool.TryParse(value.ToString(), out bool result))
            {
                return result;
            }

            throw new FormatException($"无法将 '{value}' 转换为 bool 类型");
        }

        /// <summary> 转换为int </summary>
        private static int ConvertToInt(object value)
        {
            if (value == null) return 0;
            if (value is int i) return i;
            if (value is double d) return (int)d;
            if (value is long l) return (int)l;
            if (value is short s) return s;

            if (int.TryParse(value.ToString(), out int result))
            {
                return result;
            }

            throw new FormatException($"无法将 '{value}' 转换为 int 类型");
        }

        /// <summary> 转换为short </summary>
        private static short ConvertToShort(object value)
        {
            if (value == null) return 0;
            if (value is short s) return s;
            if (value is int i) return (short)i;
            if (value is double d) return (short)d;
            if (value is long l) return (short)l;

            if (short.TryParse(value.ToString(), out short result))
            {
                return result;
            }

            throw new FormatException($"无法将 '{value}' 转换为 short 类型");
        }

        /// <summary> 转换为long </summary>
        private static long ConvertToLong(object value)
        {
            if (value == null) return 0;
            if (value is long l) return l;
            if (value is int i) return i;
            if (value is double d) return (long)d;
            if (value is short s) return s;

            if (long.TryParse(value.ToString(), out long result))
            {
                return result;
            }

            throw new FormatException($"无法将 '{value}' 转换为 long 类型");
        }

        /// <summary> 转换为float </summary>
        private static float ConvertToFloat(object value)
        {
            if (value == null) return 0f;
            if (value is float f) return f;
            if (value is double d) return (float)d;
            if (value is int i) return i;
            if (value is long l) return l;

            if (float.TryParse(value.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out float result))
            {
                return result;
            }

            throw new FormatException($"无法将 '{value}' 转换为 float 类型");
        }

        /// <summary> 转换为double </summary>
        private static double ConvertToDouble(object value)
        {
            if (value == null) return 0.0;
            if (value is double d) return d;
            if (value is float f) return f;
            if (value is int i) return i;
            if (value is long l) return l;

            if (double.TryParse(value.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
            {
                return result;
            }

            throw new FormatException($"无法将 '{value}' 转换为 double 类型");
        }

        /// <summary> 转换字符串为数组【支持int, short, long, float, double, bool, string, enum】 </summary>
        private static Array ConvertStringToArray(string input, Type elementType)
        {
            if (elementType == null)
            {
                throw new ArgumentNullException(nameof(elementType), "数组元素类型不能为空");
            }

            if (string.IsNullOrEmpty(input))
            {
                return Array.CreateInstance(elementType, 0);
            }

            string[] parts = input.Split(',');
            Array result = Array.CreateInstance(elementType, parts.Length);

            for (int i = 0; i < parts.Length; i++)
            {
                string trimmed = parts[i].Trim();

                // 处理空字符串
                if (string.IsNullOrEmpty(trimmed))
                {
                    if (elementType == typeof(string))
                        result.SetValue(null, i);
                    else
                        result.SetValue(Activator.CreateInstance(elementType), i);
                    continue;
                }

                try
                {
                    // 枚举类型
                    if (elementType.IsEnum)
                    {
                        if (Enum.TryParse(elementType, trimmed, out var enumValue))
                        {
                            result.SetValue(enumValue, i);
                        }
                        else
                        {
                            throw new FormatException($"无法将 '{trimmed}' 转换为枚举类型 {elementType.Name}");
                        }
                    }
                    // 布尔类型
                    else if (elementType == typeof(bool))
                    {
                        result.SetValue(ConvertToBool(trimmed), i);
                    }
                    // 字符串类型
                    else if (elementType == typeof(string))
                    {
                        result.SetValue(trimmed, i);
                    }
                    // int类型
                    else if (elementType == typeof(int))
                    {
                        result.SetValue(ConvertToInt(trimmed), i);
                    }
                    // short类型
                    else if (elementType == typeof(short))
                    {
                        result.SetValue(ConvertToShort(trimmed), i);
                    }
                    // long类型
                    else if (elementType == typeof(long))
                    {
                        result.SetValue(ConvertToLong(trimmed), i);
                    }
                    // float类型
                    else if (elementType == typeof(float))
                    {
                        result.SetValue(ConvertToFloat(trimmed), i);
                    }
                    // double类型
                    else if (elementType == typeof(double))
                    {
                        result.SetValue(ConvertToDouble(trimmed), i);
                    }
                    else
                    {
                        throw new NotSupportedException($"不支持的数组元素类型: {elementType.Name}");
                    }
                }
                catch (FormatException ex)
                {
                    throw new FormatException($"数组元素 [{i}] 转换失败: {ex.Message}", ex);
                }
            }

            return result;
        }

        /// <summary> 转换字符串为数组【支持int, short, long, float, double, bool, string】 </summary>
        private static Array ConvertToArray(string input, Type targetType, char separator = ',')
        {
            if (string.IsNullOrEmpty(input))
                return Array.CreateInstance(targetType, 0);

            string[] parts = input.Split(separator);
            Array result = Array.CreateInstance(targetType, parts.Length);

            for (int i = 0; i < parts.Length; i++)
            {
                string trimmed = parts[i].Trim();

                // 处理空字符串：跳过或设置默认值
                if (string.IsNullOrEmpty(trimmed))
                {
                    // 对于引用类型设置为null，值类型设置为默认值
                    if (targetType == typeof(string))
                        result.SetValue(null, i);
                    else
                        result.SetValue(Activator.CreateInstance(targetType), i);
                    continue;
                }

                try
                {
                    if (targetType == typeof(int))
                    {
                        if (int.TryParse(trimmed, out int value))
                            result.SetValue(value, i);
                        else
                            throw new FormatException($"无法将 '{trimmed}' 转换为 int 类型");
                    }
                    else if (targetType == typeof(short))
                    {
                        if (short.TryParse(trimmed, out short value))
                            result.SetValue(value, i);
                        else
                            throw new FormatException($"无法将 '{trimmed}' 转换为 short 类型");
                    }
                    else if (targetType == typeof(long))
                    {
                        if (long.TryParse(trimmed, out long value))
                            result.SetValue(value, i);
                        else
                            throw new FormatException($"无法将 '{trimmed}' 转换为 long 类型");
                    }
                    else if (targetType == typeof(float))
                    {
                        if (float.TryParse(trimmed, NumberStyles.Any, CultureInfo.InvariantCulture, out float value))
                            result.SetValue(value, i);
                        else
                            throw new FormatException($"无法将 '{trimmed}' 转换为 float 类型");
                    }
                    else if (targetType == typeof(double))
                    {
                        if (double.TryParse(trimmed, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                            result.SetValue(value, i);
                        else
                            throw new FormatException($"无法将 '{trimmed}' 转换为 double 类型");
                    }
                    else if (targetType == typeof(bool))
                    {
                        // 支持多种布尔值表示方式
                        bool value;
                        string lower = trimmed.ToLowerInvariant();
                        if (lower == "true" || lower == "1" || lower == "yes" || lower == "是")
                            value = true;
                        else if (lower == "false" || lower == "0" || lower == "no" || lower == "否")
                            value = false;
                        else if (bool.TryParse(trimmed, out value))
                        { }// 使用TryParse的结果
                        else
                            throw new FormatException($"无法将 '{trimmed}' 转换为 bool 类型");

                        result.SetValue(value, i);
                    }
                    else if (targetType == typeof(string))
                    {
                        result.SetValue(trimmed, i);
                    }
                    else
                    {
                        throw new NotSupportedException($"不支持的数组类型: {targetType.Name}");
                    }
                }
                catch (FormatException ex)
                {
                    // 保留异常链，便于定位问题
                    throw new FormatException($"数组元素 [{i}] 转换失败: {ex.Message}", ex);
                }
            }

            return result;
        }


        /// <summary> 添加Assets资源引用 </summary>
        private static void AddReference_Assets(UnityEngine.Object obj)
        {

            FieldInfo SOFieldInfo = obj.GetType().GetFields()[0];
            List<object> dataLst = ((IEnumerable)SOFieldInfo.GetValue(obj)).Cast<object>().ToList();
            if (dataLst.Count == 0) return;

            Type entityType = dataLst[0].GetType();

            FieldInfo fiedDir = null;
            FieldInfo fiedName = null;
            FieldInfo assetRefernce = null;

            FieldInfo[] fieldInfos = entityType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            for (int i = 0; i < fieldInfos.Length; i++)
            {
                var attr_dir = (AssetDirAttribute)Attribute.GetCustomAttribute(fieldInfos[i], typeof(AssetDirAttribute), false);
                if (attr_dir != null)
                {
                    //资源目录
                    fiedDir = fieldInfos[i];
                    continue;
                }

                var attr_name = (AssetNameWithExtensionAttribute)Attribute.GetCustomAttribute(fieldInfos[i], typeof(AssetNameWithExtensionAttribute), false);
                if (attr_name != null)
                {
                    //资源名(带有扩展名)
                    fiedName = fieldInfos[i];
                    continue;
                }

                var attr_assetRefernce = (AssetReferenceAttribute)Attribute.GetCustomAttribute(fieldInfos[i], typeof(AssetReferenceAttribute), false);
                if (attr_assetRefernce != null)
                {
                    //资源引用字段
                    assetRefernce = fieldInfos[i];
                    continue;
                }
            }

            if (fiedName == null) return;

            for (int i = 0; i < dataLst.Count; i++)
            {
                string dir = (string)fiedDir.GetValue(dataLst[i]);
                if (string.IsNullOrEmpty(dir)) continue;// 跳过 资源目录为空

                string nameWithExtension = (string)fiedName.GetValue(dataLst[i]);
                if (string.IsNullOrEmpty(nameWithExtension)) continue;// 跳过 资源名为空

                string rootDir = "Assets/";//默认资源所在目录
                if (string.IsNullOrWhiteSpace(dir))
                {
                    dir = rootDir;
                }
                if (dir.StartsWith(rootDir) == false)
                {
                    dir = Path.Combine(rootDir, dir);
                }
                if (dir.EndsWith("/") == false)
                {
                    dir = dir + "/";
                }

                if (assetRefernce != null)
                {
                    //加载引用
                    var assetObj = AssetDatabase.LoadAssetAtPath(dir + nameWithExtension, assetRefernce.FieldType);
                    assetRefernce.SetValue(dataLst[i], assetObj);
                }

            }
        }
    }
}

#endif
