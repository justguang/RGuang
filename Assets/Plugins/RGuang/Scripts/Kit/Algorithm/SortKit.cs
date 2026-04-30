using System;

namespace RGuang.Kit
{
    /// <summary>
    /// 排序算法工具类
    /// 提供冒泡、选择、插入、快速、归并等常用排序算法
    /// </summary>
    public static class SortKit
    {
        #region 辅助方法

        private static void Swap(ref int a, ref int b)
        {
            if (a != b) // 避免不必要的交换
            {
                int tmp = a;
                a = b;
                b = tmp;
            }
        }

        private static void Swap<T>(ref T a, ref T b)
        {
            T tmp = a;
            a = b;
            b = tmp;
        }

        #endregion

        #region 冒泡排序

        /// <summary>
        /// 冒泡排序（int数组）
        /// 时间复杂度: O(n²)，空间复杂度: O(1)，稳定排序
        /// </summary>
        /// <param name="arr">要排序的数组</param>
        /// <exception cref="ArgumentNullException">数组为null时抛出</exception>
        public static void BubbleSort(int[] arr)
        {
            if (arr == null || arr.Length <= 1)
                return;

            int n = arr.Length;
            bool swapped;
            
            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;
                for (int j = 0; j < n - 1 - i; j++) 
                {
                    if (arr[j] > arr[j + 1])
                    {
                        Swap(ref arr[j], ref arr[j + 1]);
                        swapped = true;
                    }
                }

                // 如果一轮都没有发生交换，说明数组已有序
                if (!swapped)
                    break;
            }
        }

        /// <summary>
        /// 冒泡排序（泛型数组）
        /// 时间复杂度: O(n²)，空间复杂度: O(1)，稳定排序
        /// </summary>
        /// <typeparam name="T">元素类型，必须实现IComparable</typeparam>
        /// <param name="arr">要排序的数组</param>
        public static void BubbleSort<T>(T[] arr) where T : IComparable<T>
        {
            if (arr == null || arr.Length <= 1)
                return;

            int n = arr.Length;
            bool swapped;
            
            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (arr[j].CompareTo(arr[j + 1]) > 0)
                    {
                        Swap(ref arr[j], ref arr[j + 1]);
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }
        }

        /// <summary>
        /// 优化的双向冒泡排序（鸡尾酒排序）
        /// 时间复杂度: O(n²)，但在部分有序情况下表现更好
        /// </summary>
        /// <param name="arr">要排序的数组</param>
        public static void CocktailShakerSort(int[] arr)
        {
            if (arr == null || arr.Length <= 1)
                return;

            int n = arr.Length;
            bool swapped;
            int start = 0;
            int end = n - 1;

            while (start < end)
            {
                swapped = false;
                
                // 前向冒泡，找到最大值移动到末尾
                for (int j = start; j < end; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        Swap(ref arr[j], ref arr[j + 1]);
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;

                end--;
                swapped = false;

                // 后向冒泡，找到最小值移动到前端
                for (int j = end; j > start; j--)
                {
                    if (arr[j] < arr[j - 1])
                    {
                        Swap(ref arr[j], ref arr[j - 1]);
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;

                start++;
            }
        }

        #endregion

        #region 选择排序

        /// <summary>
        /// 选择排序（int数组）
        /// 时间复杂度: O(n²)，空间复杂度: O(1)，不稳定排序
        /// </summary>
        /// <param name="arr">要排序的数组</param>
        public static void SelectionSort(int[] arr)
        {
            if (arr == null || arr.Length <= 1)
                return;

            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++) 
                {
                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }
                
                if (minIndex != i)
                {
                    Swap(ref arr[i], ref arr[minIndex]);
                }
            }
        }

        /// <summary>
        /// 选择排序（泛型数组）
        /// 时间复杂度: O(n²)，空间复杂度: O(1)，不稳定排序
        /// </summary>
        /// <typeparam name="T">元素类型，必须实现IComparable</typeparam>
        /// <param name="arr">要排序的数组</param>
        public static void SelectionSort<T>(T[] arr) where T : IComparable<T>
        {
            if (arr == null || arr.Length <= 1)
                return;

            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j].CompareTo(arr[minIndex]) < 0)
                    {
                        minIndex = j;
                    }
                }
                
                if (minIndex != i)
                {
                    Swap(ref arr[i], ref arr[minIndex]);
                }
            }
        }

        #endregion

        #region 插入排序

        /// <summary>
        /// 插入排序（int数组）
        /// 时间复杂度: O(n²)，空间复杂度: O(1)，稳定排序
        /// 适合小规模数据或基本有序的数据
        /// </summary>
        /// <param name="arr">要排序的数组</param>
        public static void InsertionSort(int[] arr)
        {
            if (arr == null || arr.Length <= 1)
                return;

            int n = arr.Length;
            for (int i = 1; i < n; i++) 
            {
                int key = arr[i];
                int j = i - 1;
                
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }

        /// <summary>
        /// 插入排序（泛型数组）
        /// 时间复杂度: O(n²)，空间复杂度: O(1)，稳定排序
        /// </summary>
        /// <typeparam name="T">元素类型，必须实现IComparable</typeparam>
        /// <param name="arr">要排序的数组</param>
        public static void InsertionSort<T>(T[] arr) where T : IComparable<T>
        {
            if (arr == null || arr.Length <= 1)
                return;

            int n = arr.Length;
            for (int i = 1; i < n; i++)
            {
                T key = arr[i];
                int j = i - 1;
                
                while (j >= 0 && arr[j].CompareTo(key) > 0)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }

        #endregion

        #region 快速排序

        /// <summary>
        /// 快速排序（int数组）- 公共入口
        /// 平均时间复杂度: O(n log n)，最坏: O(n²)，空间复杂度: O(log n)，不稳定排序
        /// </summary>
        /// <param name="arr">要排序的数组</param>
        public static void QuickSort(int[] arr)
        {
            if (arr == null || arr.Length <= 1)
                return;

            QuickSort(arr, 0, arr.Length - 1);
        }

        /// <summary>
        /// 快速排序（int数组）- 递归实现
        /// </summary>
        /// <param name="arr">要排序的数组</param>
        /// <param name="low">起始索引</param>
        /// <param name="high">结束索引</param>
        public static void QuickSort(int[] arr, int low, int high)
        {
            if (low < high)
            {
                int pivotIndex = Partition(arr, low, high);
                QuickSort(arr, low, pivotIndex - 1);
                QuickSort(arr, pivotIndex + 1, high);
            }
        }

        /// <summary>
        /// 快速排序（泛型数组）- 公共入口
        /// </summary>
        /// <typeparam name="T">元素类型，必须实现IComparable</typeparam>
        /// <param name="arr">要排序的数组</param>
        public static void QuickSort<T>(T[] arr) where T : IComparable<T>
        {
            if (arr == null || arr.Length <= 1)
                return;

            QuickSort(arr, 0, arr.Length - 1);
        }

        /// <summary>
        /// 快速排序（泛型数组）- 递归实现
        /// </summary>
        /// <typeparam name="T">元素类型，必须实现IComparable</typeparam>
        /// <param name="arr">要排序的数组</param>
        /// <param name="low">起始索引</param>
        /// <param name="high">结束索引</param>
        public static void QuickSort<T>(T[] arr, int low, int high) where T : IComparable<T>
        {
            if (low < high)
            {
                int pivotIndex = Partition(arr, low, high);
                QuickSort(arr, low, pivotIndex - 1);
                QuickSort(arr, pivotIndex + 1, high);
            }
        }

        private static int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;
            
            for (int j = low; j < high; j++)
            {
                if (arr[j] <= pivot)
                {
                    i++;
                    Swap(ref arr[i], ref arr[j]);
                }
            }
            
            Swap(ref arr[i + 1], ref arr[high]);
            return i + 1;
        }

        private static int Partition<T>(T[] arr, int low, int high) where T : IComparable<T>
        {
            T pivotValue = arr[high];
            int i = low - 1;
            
            for (int j = low; j < high; j++)
            {
                if (arr[j].CompareTo(pivotValue) <= 0)
                {
                    i++;
                    Swap(ref arr[i], ref arr[j]);
                }
            }
            
            Swap(ref arr[i + 1], ref arr[high]);
            return i + 1;
        }

        #endregion

        #region 归并排序

        /// <summary>
        /// 归并排序（int数组）- 公共入口
        /// 时间复杂度: O(n log n)，空间复杂度: O(n)，稳定排序
        /// </summary>
        /// <param name="arr">要排序的数组</param>
        public static void MergeSort(int[] arr)
        {
            if (arr == null || arr.Length <= 1)
                return;

            MergeSort(arr, 0, arr.Length - 1);
        }

        /// <summary>
        /// 归并排序（int数组）- 递归实现
        /// </summary>
        /// <param name="arr">要排序的数组</param>
        /// <param name="left">起始索引</param>
        /// <param name="right">结束索引</param>
        public static void MergeSort(int[] arr, int left, int right)
        {
            if (left >= right)
                return;

            int mid = left + (right - left) / 2;
            MergeSort(arr, left, mid);
            MergeSort(arr, mid + 1, right);
            Merge(arr, left, mid, right);
        }

        private static void Merge(int[] arr, int left, int mid, int right)
        {
            int[] tmp = new int[right - left + 1];
            int i = left;
            int j = mid + 1;
            int k = 0;

            while (i <= mid && j <= right)
            {
                if (arr[i] <= arr[j])
                {
                    tmp[k++] = arr[i++];
                }
                else
                {
                    tmp[k++] = arr[j++];
                }
            }

            while (i <= mid)
            {
                tmp[k++] = arr[i++];
            }

            while (j <= right)
            {
                tmp[k++] = arr[j++];
            }

            Array.Copy(tmp, 0, arr, left, tmp.Length);
        }

        /// <summary>
        /// 归并排序（泛型数组）- 公共入口
        /// </summary>
        /// <typeparam name="T">元素类型，必须实现IComparable</typeparam>
        /// <param name="arr">要排序的数组</param>
        public static void MergeSort<T>(T[] arr) where T : IComparable<T>
        {
            if (arr == null || arr.Length <= 1)
                return;

            MergeSort(arr, 0, arr.Length - 1);
        }

        /// <summary>
        /// 归并排序（泛型数组）- 递归实现
        /// </summary>
        /// <typeparam name="T">元素类型，必须实现IComparable</typeparam>
        /// <param name="arr">要排序的数组</param>
        /// <param name="left">起始索引</param>
        /// <param name="right">结束索引</param>
        public static void MergeSort<T>(T[] arr, int left, int right) where T : IComparable<T>
        {
            if (left >= right)
                return;

            int mid = left + (right - left) / 2;
            MergeSort(arr, left, mid);
            MergeSort(arr, mid + 1, right);
            Merge(arr, left, mid, right);
        }

        private static void Merge<T>(T[] arr, int left, int mid, int right) where T : IComparable<T>
        {
            T[] tmp = new T[right - left + 1];
            int i = left;
            int j = mid + 1;
            int k = 0;

            while (i <= mid && j <= right)
            {
                if (arr[i].CompareTo(arr[j]) <= 0)
                {
                    tmp[k++] = arr[i++];
                }
                else
                {
                    tmp[k++] = arr[j++];
                }
            }

            while (i <= mid)
            {
                tmp[k++] = arr[i++];
            }

            while (j <= right)
            {
                tmp[k++] = arr[j++];
            }

            Array.Copy(tmp, 0, arr, left, tmp.Length);
        }

        #endregion
    }
}
