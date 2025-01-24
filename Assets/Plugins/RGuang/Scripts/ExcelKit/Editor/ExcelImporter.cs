#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using UnityEditor;

namespace RGuang.ExcelKit
{
    /// <summary>
    /// excel表转Unity ScriptableObject 数据
    /// </summary>
    public partial class ExcelImporter : AssetPostprocessor
    {
        #region -- ExcelAssetInfo Cached --
        private class ExcelAssetInfo
        {
            public Type AssetType { get; set; }
            public ExcelAssetAttribute Attribute { get; set; }
        }

        private static List<ExcelAssetInfo> m_cachedExcelAssetInfos = null; // Clear on compile.
        #endregion



        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            bool imported = false;
            foreach (string path in importedAssets)
            {

                if (Path.GetExtension(path) == ".xls" || Path.GetExtension(path) == ".xlsx")
                {
                    FindExcelAssetInfos(out m_cachedExcelAssetInfos);

                    var excelName = Path.GetFileNameWithoutExtension(path);
                    if (excelName.StartsWith("~$")) continue;

                    List<ExcelAssetInfo> excelAssetLst = m_cachedExcelAssetInfos.FindAll(i => i.Attribute.ExcelName.StartsWith(excelName));

                    IWorkbook book = LoadBook(path);
                    for (int i = 0; i < excelAssetLst.Count; i++)
                    {
                        ImportExcel(book, excelAssetLst[i], path);
                    }

                    book.Close();
                    imported = true;
                }
            }

            if (imported)
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
        }


        // -- 遍历获取所有 ExcelAssetInfo
        private static void FindExcelAssetInfos(out List<ExcelAssetInfo> excelAssetInfoLst)
        {
            excelAssetInfoLst = new List<ExcelAssetInfo>();

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var type in assembly.GetTypes())
                {
                    var excelAssetAttributes = type.GetCustomAttributes(typeof(ExcelAssetAttribute), false);
                    if (excelAssetAttributes.Length > 0)
                    {
                        var attribute = (ExcelAssetAttribute)excelAssetAttributes[0];
                        if (string.IsNullOrWhiteSpace(attribute.ExcelName) == false
                            && string.IsNullOrWhiteSpace(attribute.ExcelSheetName) == false)
                        {
                            excelAssetInfoLst.Add(new ExcelAssetInfo { AssetType = type, Attribute = attribute });
                        }
                    }
                }
            }
        }





        /// <summary>
        /// FileOpen读取Excel
        /// </summary>
        /// <param name="excelPath"></param>
        /// <returns></returns>
        private static IWorkbook LoadBook(string excelPath)
        {
            using (FileStream stream = File.Open(excelPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                if (Path.GetExtension(excelPath) == ".xls") return new HSSFWorkbook(stream);
                else return new XSSFWorkbook(stream);
            }
        }








    }

}


#endif


