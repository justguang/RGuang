using System;
using System.Collections.Generic;
using UnityEngine;

namespace RGuang.ExcelKit.Example
{

    [ExcelAsset(hideFlags: HideFlags.NotEditable,
                saveDataPath: "Assets/Plugins/RGuang/Scripts/ExcelKit/Example/Excels",
                excelName: "ConfigItems",
                excelSheet: "资源配置_数组",
                fieldStartRow: 2,
                fieldStartColumn: 1,
                enableLog: true)]
    public class SO_ExcelExample2Array : ScriptableObject
    {
        public List<MyArray_SOInfo> DataLst;
    }




    [System.Serializable]
    public class MyArray_SOInfo
    {
        public string Id;
        public string Name;
        public int[] IntArr;
        public bool[] BoolArr;
        public string[] StringArr;

    }


}
