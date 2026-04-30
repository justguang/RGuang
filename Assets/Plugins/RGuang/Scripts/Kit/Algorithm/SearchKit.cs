using System;
using System.Collections.Generic;

namespace RGuang.Kit
{
    /// <summary>
    /// 查找算法工具类
    /// 提供线性搜索、二分搜索等常用查找算法
    /// </summary>
    public static class SearchKit
    {
        #region 线性搜索
        
        /// <summary>
        /// 线性搜索（int数组）
        /// 时间复杂度: O(n)
        /// </summary>
        /// <param name="arr">要搜索的数组</param>
        /// <param name="target">目标值</param>
        /// <returns>找到返回索引，未找到返回-1</returns>
        public static int LinearSearch(int[] arr, int target)
        {
            if (arr == null || arr.Length == 0)
                return -1;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == target)
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// 线性搜索（泛型数组）
        /// 时间复杂度: O(n)
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="arr">要搜索的数组</param>
        /// <param name="target">目标值</param>
        /// <returns>找到返回索引，未找到返回-1</returns>
        public static int LinearSearch<T>(T[] arr, T target)
        {
            if (arr == null || arr.Length == 0)
                return -1;

            for (int i = 0; i < arr.Length; i++)
            {
                // 安全比较：处理null情况
                if (EqualityComparer<T>.Default.Equals(arr[i], target))
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// 线性搜索（List）
        /// 时间复杂度: O(n)
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="list">要搜索的列表</param>
        /// <param name="target">目标值</param>
        /// <returns>找到返回索引，未找到返回-1</returns>
        public static int LinearSearch<T>(IList<T> list, T target)
        {
            if (list == null || list.Count == 0)
                return -1;

            for (int i = 0; i < list.Count; i++)
            {
                if (EqualityComparer<T>.Default.Equals(list[i], target))
                    return i;
            }
            return -1;
        }
        
        #endregion

        #region 二分查找
        
        /// <summary>
        /// 二分搜索（int数组）
        /// 注意：数组必须是已排序的（升序）
        /// 时间复杂度: O(log n)
        /// </summary>
        /// <param name="sortedArr">已排序的数组（升序）</param>
        /// <param name="target">目标值</param>
        /// <returns>找到返回索引，未找到返回-1</returns>
        public static int BinarySearch(int[] sortedArr, int target)
        {
            if (sortedArr == null || sortedArr.Length == 0)
                return -1;

            int left = 0;
            int right = sortedArr.Length - 1;

            while (left <= right)
            {
                // 防止整数溢出
                int mid = left + (right - left) / 2;

                if (sortedArr[mid] == target)
                    return mid;
                else if (sortedArr[mid] < target)
                    left = mid + 1;
                else
                    right = mid - 1;
            }

            return -1;
        }

        /// <summary>
        /// 二分搜索（泛型数组）
        /// 注意：数组必须是已排序的（升序）
        /// 时间复杂度: O(log n)
        /// </summary>
        /// <typeparam name="T">元素类型，必须实现IComparable</typeparam>
        /// <param name="sortedArr">已排序的数组（升序）</param>
        /// <param name="target">目标值</param>
        /// <returns>找到返回索引，未找到返回-1</returns>
        public static int BinarySearch<T>(T[] sortedArr, T target) where T : IComparable<T>
        {
            if (sortedArr == null || sortedArr.Length == 0)
                return -1;

            int left = 0;
            int right = sortedArr.Length - 1;

            while (left <= right)
            {
                // 防止整数溢出
                int mid = left + (right - left) / 2;
                int comparison = sortedArr[mid].CompareTo(target);

                if (comparison == 0)
                    return mid;
                else if (comparison < 0)
                    left = mid + 1;
                else
                    right = mid - 1;
            }

            return -1;
        }

        /// <summary>
        /// 二分搜索（List）
        /// 注意：列表必须是已排序的（升序）
        /// 时间复杂度: O(log n)
        /// </summary>
        /// <typeparam name="T">元素类型，必须实现IComparable</typeparam>
        /// <param name="sortedList">已排序的列表（升序）</param>
        /// <param name="target">目标值</param>
        /// <returns>找到返回索引，未找到返回-1</returns>
        public static int BinarySearch<T>(IList<T> sortedList, T target) where T : IComparable<T>
        {
            if (sortedList == null || sortedList.Count == 0)
                return -1;

            int left = 0;
            int right = sortedList.Count - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int comparison = sortedList[mid].CompareTo(target);

                if (comparison == 0)
                    return mid;
                else if (comparison < 0)
                    left = mid + 1;
                else
                    right = mid - 1;
            }

            return -1;
        }
        
        #endregion

        #region 随机选择

        /// <summary>
        /// 从列表中随机选择一个元素
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="list">源列表</param>
        /// <returns>随机选择的元素</returns>
        /// <exception cref="ArgumentNullException">列表为null时抛出</exception>
        /// <exception cref="ArgumentException">列表为空时抛出</exception>
        public static T ChooseOne<T>(IList<T> list)
        {
            if (list == null)
                throw new ArgumentNullException(nameof(list));
            
            if (list.Count == 0)
                throw new ArgumentException("列表不能为空", nameof(list));

            return list[UnityEngine.Random.Range(0, list.Count)];
        }

        /// <summary>
        /// 从数组中随机选择一个元素
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="arr">源数组</param>
        /// <returns>随机选择的元素</returns>
        /// <exception cref="ArgumentNullException">数组为null时抛出</exception>
        /// <exception cref="ArgumentException">数组为空时抛出</exception>
        public static T ChooseOne<T>(T[] arr)
        {
            if (arr == null)
                throw new ArgumentNullException(nameof(arr));
            
            if (arr.Length == 0)
                throw new ArgumentException("数组不能为空", nameof(arr));

            return arr[UnityEngine.Random.Range(0, arr.Length)];
        }

        #endregion
    }
}
