using System;
using System.Collections.Generic;

namespace RGuang.Kit
{
    /// <summary>
    /// 统一集合对象池，支持 C# 常见集合类型
    /// 
    /// 功能特性：
    /// - 支持 6 种集合类型：List, Dictionary, HashSet, Queue, Stack, LinkedList
    /// - 零装箱操作：使用泛型隔离避免类型转换开销
    /// - FIFO 策略：基于 Queue 管理，确保对象复用均匀
    /// - 容量保护：自动丢弃大容量对象（&gt;1024），防止内存浪费
    /// 
    /// 性能优势：
    /// - 减少 GC 压力：复用对象避免频繁分配
    /// - 降低内存碎片：控制集合容量增长
    /// - 提升缓存命中率：FIFO 策略优化内存访问模式
    /// </summary>
    public static class CollectionPool
    {
        #region List Pool - 列表对象池

        /// <summary>
        /// List 对象池管理器（泛型类，避免装箱）
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        private static class ListPool<T>
        {
            /// <summary>
            /// 对象队列：存储可复用的 List 实例（FIFO 策略）
            /// </summary>
            static Queue<List<T>> s_Queue = new Queue<List<T>>(8);

            /// <summary>
            /// 从池中获取 List 对象
            /// </summary>
            /// <param name="capacity">初始容量【默认8】</param>
            /// <returns>List 实例（已清空）</returns>
            public static List<T> Get(int capacity = 8)
            {
                if (s_Queue.Count == 0)
                {
                    return new List<T>(capacity);
                }
                var list = s_Queue.Dequeue();
                list.Clear();
                return list;
            }

            /// <summary>
            /// 将 List 回收到对象池
            /// </summary>
            /// <param name="toRelease">待回收的 List</param>
            /// <remarks>空值会被忽略；容量超过 1024 的对象不会被回收；回收前会自动 Clear 内容</remarks>
            public static void Release(List<T> toRelease)
            {
                if (toRelease == null) return;
                
                // 容量过大时不回收，避免内存浪费
                if (toRelease.Capacity > 1024)
                {
                    return;
                }
                
                toRelease.Clear();
                s_Queue.Enqueue(toRelease);
            }
        }

        /// <summary>
        /// 从对象池获取 List 实例
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="capacity">初始容量【默认8】</param>
        /// <returns>清空的 List 实例</returns>
        public static List<T> GetList<T>(int capacity = 8)
        {
            return ListPool<T>.Get(capacity);
        }

        /// <summary>
        /// 从对象池获取带初始元素的 List 实例
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="item">初始元素</param>
        /// <param name="capacity">初始容量【默认8】</param>
        /// <returns>包含指定元素的 List 实例</returns>
        public static List<T> GetList<T>(T item, int capacity = 8)
        {
            var list = ListPool<T>.Get(capacity);
            list.Add(item);
            return list;
        }

        /// <summary>
        /// 从对象池获取带初始集合的 List 实例
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="collection">用于初始化的集合</param>
        /// <param name="capacity">初始容量【默认8】</param>
        /// <returns>包含指定集合元素的 List 实例</returns>
        public static List<T> GetList<T>(IEnumerable<T> collection, int capacity = 8)
        {
            var list = ListPool<T>.Get(capacity);
            list.AddRange(collection);
            return list;
        }

        /// <summary>
        /// 将 List 回收到对象池
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="toRelease">待回收的 List</param>
        public static void ReleaseList<T>(List<T> toRelease)
        {
            ListPool<T>.Release(toRelease);
        }

        #endregion

        #region Dictionary Pool - 字典对象池

        /// <summary>
        /// Dictionary 对象池管理器（泛型类，避免装箱）
        /// </summary>
        /// <typeparam name="TKey">键类型</typeparam>
        /// <typeparam name="TValue">值类型</typeparam>
        private static class DictionaryPool<TKey, TValue>
        {
            /// <summary>
            /// 对象队列：存储可复用的 Dictionary 实例（FIFO 策略）
            /// </summary>
            static Queue<Dictionary<TKey, TValue>> s_Queue = new Queue<Dictionary<TKey, TValue>>(8);

            /// <summary>
            /// 从池中获取 Dictionary 对象
            /// </summary>
            /// <param name="capacity">初始容量【默认8】</param>
            /// <returns>Dictionary 实例（已清空）</returns>
            public static Dictionary<TKey, TValue> Get(int capacity = 8)
            {
                if (s_Queue.Count == 0)
                {
                    return new Dictionary<TKey, TValue>(capacity);
                }
                var dict = s_Queue.Dequeue();
                dict.Clear();
                return dict;
            }

            /// <summary>
            /// 将 Dictionary 回收到对象池
            /// </summary>
            /// <param name="toRelease">待回收的 Dictionary</param>
            /// <remarks>空值会被忽略；元素数量超过 1024 的对象不会被回收；回收前会自动 Clear 内容</remarks>
            public static void Release(Dictionary<TKey, TValue> toRelease)
            {
                if (toRelease == null) return;
                
                // 容量过大时不回收，避免内存浪费
                if (toRelease.Count > 1024)
                {
                    return;
                }
                
                toRelease.Clear();
                s_Queue.Enqueue(toRelease);
            }
        }

        /// <summary>
        /// 从对象池获取 Dictionary 实例
        /// </summary>
        /// <typeparam name="TKey">键类型</typeparam>
        /// <typeparam name="TValue">值类型</typeparam>
        /// <param name="capacity">初始容量【默认8】</param>
        /// <returns>清空的 Dictionary 实例</returns>
        public static Dictionary<TKey, TValue> GetDictionary<TKey, TValue>(int capacity = 8)
        {
            return DictionaryPool<TKey, TValue>.Get(capacity);
        }

        /// <summary>
        /// 从对象池获取带初始键值对的 Dictionary 实例
        /// </summary>
        /// <typeparam name="TKey">键类型</typeparam>
        /// <typeparam name="TValue">值类型</typeparam>
        /// <param name="keyValuePair">初始键值对</param>
        /// <param name="capacity">初始容量【默认8】</param>
        /// <returns>包含指定键值对的 Dictionary 实例</returns>
        public static Dictionary<TKey, TValue> GetDictionary<TKey, TValue>(KeyValuePair<TKey, TValue> keyValuePair, int capacity = 8)
        {
            var dict = DictionaryPool<TKey, TValue>.Get(capacity);
            dict.Add(keyValuePair.Key, keyValuePair.Value);
            return dict;
        }

        /// <summary>
        /// 从对象池获取带初始集合的 Dictionary 实例
        /// </summary>
        /// <typeparam name="TKey">键类型</typeparam>
        /// <typeparam name="TValue">值类型</typeparam>
        /// <param name="collection">用于初始化的键值对集合</param>
        /// <param name="capacity">初始容量【默认8】</param>
        /// <returns>包含指定集合元素的 Dictionary 实例</returns>
        public static Dictionary<TKey, TValue> GetDictionary<TKey, TValue>(ICollection<KeyValuePair<TKey, TValue>> collection, int capacity = 8)
        {
            var dict = DictionaryPool<TKey, TValue>.Get(capacity);
            foreach (var kvp in collection)
            {
                dict.Add(kvp.Key, kvp.Value);
            }
            return dict;
        }

        /// <summary>
        /// 将 Dictionary 回收到对象池
        /// </summary>
        /// <typeparam name="TKey">键类型</typeparam>
        /// <typeparam name="TValue">值类型</typeparam>
        /// <param name="toRelease">待回收的 Dictionary</param>
        public static void ReleaseDictionary<TKey, TValue>(Dictionary<TKey, TValue> toRelease)
        {
            DictionaryPool<TKey, TValue>.Release(toRelease);
        }

        #endregion

        #region HashSet Pool - 哈希集对象池

        /// <summary>
        /// HashSet 对象池管理器（泛型类，避免装箱）
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        private static class HashSetPool<T>
        {
            /// <summary>
            /// 对象队列：存储可复用的 HashSet 实例（FIFO 策略）
            /// </summary>
            static Queue<HashSet<T>> s_Queue = new Queue<HashSet<T>>(8);

            /// <summary>
            /// 从池中获取 HashSet 对象
            /// </summary>
            /// <param name="capacity">初始容量【默认8】</param>
            /// <returns>HashSet 实例（已清空）</returns>
            public static HashSet<T> Get(int capacity = 8)
            {
                if (s_Queue.Count == 0)
                {
                    return new HashSet<T>();
                }
                var set = s_Queue.Dequeue();
                set.Clear();
                return set;
            }

            /// <summary>
            /// 将 HashSet 回收到对象池
            /// </summary>
            /// <param name="toRelease">待回收的 HashSet</param>
            /// <remarks>空值会被忽略；元素数量超过 1024 的对象不会被回收；回收前会自动 Clear 内容</remarks>
            public static void Release(HashSet<T> toRelease)
            {
                if (toRelease == null) return;
                
                // 容量过大时不回收，避免内存浪费
                if (toRelease.Count > 1024)
                {
                    return;
                }
                
                toRelease.Clear();
                s_Queue.Enqueue(toRelease);
            }
        }

        /// <summary>
        /// 从对象池获取 HashSet 实例
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="capacity">初始容量【默认8】</param>
        /// <returns>清空的 HashSet 实例</returns>
        public static HashSet<T> GetHashSet<T>(int capacity = 8)
        {
            return HashSetPool<T>.Get(capacity);
        }

        /// <summary>
        /// 从对象池获取带初始元素的 HashSet 实例
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="item">初始元素</param>
        /// <param name="capacity">初始容量【默认8】</param>
        /// <returns>包含指定元素的 HashSet 实例</returns>
        public static HashSet<T> GetHashSet<T>(T item, int capacity = 8)
        {
            var set = HashSetPool<T>.Get(capacity);
            set.Add(item);
            return set;
        }

        /// <summary>
        /// 从对象池获取带初始集合的 HashSet 实例
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="collection">用于初始化的集合</param>
        /// <param name="capacity">初始容量【默认8】</param>
        /// <returns>包含指定集合元素的 HashSet 实例</returns>
        public static HashSet<T> GetHashSet<T>(IEnumerable<T> collection, int capacity = 8)
        {
            var set = HashSetPool<T>.Get(capacity);
            foreach (var item in collection)
            {
                set.Add(item);
            }
            return set;
        }

        /// <summary>
        /// 将 HashSet 回收到对象池
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="toRelease">待回收的 HashSet</param>
        public static void ReleaseHashSet<T>(HashSet<T> toRelease)
        {
            HashSetPool<T>.Release(toRelease);
        }

        #endregion

        #region Queue Pool - 队列对象池

        /// <summary>
        /// Queue 对象池管理器（泛型类，避免装箱）
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        private static class QueuePool<T>
        {
            /// <summary>
            /// 对象队列：存储可复用的 Queue 实例（FIFO 策略）
            /// </summary>
            static Queue<Queue<T>> s_Queue = new Queue<Queue<T>>(8);

            /// <summary>
            /// 从池中获取 Queue 对象
            /// </summary>
            /// <param name="capacity">初始容量【默认8】</param>
            /// <returns>Queue 实例（已清空）</returns>
            public static Queue<T> Get(int capacity = 8)
            {
                if (s_Queue.Count == 0)
                {
                    return new Queue<T>(capacity);
                }
                var queue = s_Queue.Dequeue();
                queue.Clear();
                return queue;
            }

            /// <summary>
            /// 将 Queue 回收到对象池
            /// </summary>
            /// <param name="toRelease">待回收的 Queue</param>
            /// <remarks>空值会被忽略；元素数量超过 1024 的对象不会被回收；回收前会自动 Clear 内容</remarks>
            public static void Release(Queue<T> toRelease)
            {
                if (toRelease == null) return;
                
                // 容量过大时不回收，避免内存浪费
                if (toRelease.Count > 1024)
                {
                    return;
                }
                
                toRelease.Clear();
                s_Queue.Enqueue(toRelease);
            }
        }

        /// <summary>
        /// 从对象池获取 Queue 实例
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="capacity">初始容量【默认8】</param>
        /// <returns>清空的 Queue 实例</returns>
        public static Queue<T> GetQueue<T>(int capacity = 8)
        {
            return QueuePool<T>.Get(capacity);
        }

        /// <summary>
        /// 从对象池获取带初始元素的 Queue 实例
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="item">初始元素</param>
        /// <param name="capacity">初始容量【默认8】</param>
        /// <returns>包含指定元素的 Queue 实例</returns>
        public static Queue<T> GetQueue<T>(T item, int capacity = 8)
        {
            var queue = QueuePool<T>.Get(capacity);
            queue.Enqueue(item);
            return queue;
        }

        /// <summary>
        /// 从对象池获取带初始集合的 Queue 实例
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="collection">用于初始化的集合</param>
        /// <param name="capacity">初始容量【默认8】</param>
        /// <returns>包含指定集合元素的 Queue 实例</returns>
        public static Queue<T> GetQueue<T>(IEnumerable<T> collection, int capacity = 8)
        {
            var queue = QueuePool<T>.Get(capacity);
            foreach (var item in collection)
            {
                queue.Enqueue(item);
            }
            return queue;
        }

        /// <summary>
        /// 将 Queue 回收到对象池
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="toRelease">待回收的 Queue</param>
        public static void ReleaseQueue<T>(Queue<T> toRelease)
        {
            QueuePool<T>.Release(toRelease);
        }

        #endregion

        #region Stack Pool - 栈对象池

        /// <summary>
        /// Stack 对象池管理器（泛型类，避免装箱）
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        private static class StackPool<T>
        {
            /// <summary>
            /// 对象队列：存储可复用的 Stack 实例（FIFO 策略）
            /// </summary>
            static Queue<System.Collections.Generic.Stack<T>> s_Queue = new Queue<System.Collections.Generic.Stack<T>>(8);

            /// <summary>
            /// 从池中获取 Stack 对象
            /// </summary>
            /// <param name="capacity">初始容量【默认8】</param>
            /// <returns>Stack 实例（已清空）</returns>
            public static System.Collections.Generic.Stack<T> Get(int capacity = 8)
            {
                if (s_Queue.Count == 0)
                {
                    return new System.Collections.Generic.Stack<T>(capacity);
                }
                var stack = s_Queue.Dequeue();
                stack.Clear();
                return stack;
            }

            /// <summary>
            /// 将 Stack 回收到对象池
            /// </summary>
            /// <param name="toRelease">待回收的 Stack</param>
            /// <remarks>空值会被忽略；元素数量超过 1024 的对象不会被回收；回收前会自动 Clear 内容</remarks>
            public static void Release(System.Collections.Generic.Stack<T> toRelease)
            {
                if (toRelease == null) return;
                
                // 容量过大时不回收，避免内存浪费
                if (toRelease.Count > 1024)
                {
                    return;
                }
                
                toRelease.Clear();
                s_Queue.Enqueue(toRelease);
            }
        }

        /// <summary>
        /// 从对象池获取 Stack 实例
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="capacity">初始容量【默认8】</param>
        /// <returns>清空的 Stack 实例</returns>
        public static System.Collections.Generic.Stack<T> GetStack<T>(int capacity = 8)
        {
            return StackPool<T>.Get(capacity);
        }

        /// <summary>
        /// 从对象池获取带初始元素的 Stack 实例
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="item">初始元素</param>
        /// <param name="capacity">初始容量【默认8】</param>
        /// <returns>包含指定元素的 Stack 实例</returns>
        public static System.Collections.Generic.Stack<T> GetStack<T>(T item, int capacity = 8)
        {
            var stack = StackPool<T>.Get(capacity);
            stack.Push(item);
            return stack;
        }

        /// <summary>
        /// 从对象池获取带初始集合的 Stack 实例
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="collection">用于初始化的集合</param>
        /// <param name="capacity">初始容量【默认8】</param>
        /// <returns>包含指定集合元素的 Stack 实例</returns>
        public static System.Collections.Generic.Stack<T> GetStack<T>(IEnumerable<T> collection, int capacity = 8)
        {
            var stack = StackPool<T>.Get(capacity);
            foreach (var item in collection)
            {
                stack.Push(item);
            }
            return stack;
        }

        /// <summary>
        /// 将 Stack 回收到对象池
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="toRelease">待回收的 Stack</param>
        public static void ReleaseStack<T>(System.Collections.Generic.Stack<T> toRelease)
        {
            StackPool<T>.Release(toRelease);
        }

        #endregion

        #region LinkedList Pool - 链表对象池

        /// <summary>
        /// LinkedList 对象池管理器（泛型类，避免装箱）
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        private static class LinkedListPool<T>
        {
            /// <summary>
            /// 对象队列：存储可复用的 LinkedList 实例（FIFO 策略）
            /// </summary>
            static Queue<LinkedList<T>> s_Queue = new Queue<LinkedList<T>>(8);

            /// <summary>
            /// 从池中获取 LinkedList 对象
            /// </summary>
            /// <returns>LinkedList 实例（已清空）</returns>
            public static LinkedList<T> Get()
            {
                if (s_Queue.Count == 0)
                {
                    return new LinkedList<T>();
                }
                var list = s_Queue.Dequeue();
                list.Clear();
                return list;
            }

            /// <summary>
            /// 将 LinkedList 回收到对象池
            /// </summary>
            /// <param name="toRelease">待回收的 LinkedList</param>
            /// <remarks>空值会被忽略；节点数量超过 1024 的对象不会被回收；回收前会自动 Clear 内容</remarks>
            public static void Release(LinkedList<T> toRelease)
            {
                if (toRelease == null) return;
                
                // 节点数过多时不回收，避免内存浪费
                if (toRelease.Count > 1024)
                {
                    return;
                }
                
                toRelease.Clear();
                s_Queue.Enqueue(toRelease);
            }
        }

        /// <summary>
        /// 从对象池获取 LinkedList 实例
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <returns>清空的 LinkedList 实例</returns>
        public static LinkedList<T> GetLinkedList<T>()
        {
            return LinkedListPool<T>.Get();
        }

        /// <summary>
        /// 从对象池获取带初始元素的 LinkedList 实例
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="item">初始元素</param>
        /// <returns>包含指定元素的 LinkedList 实例</returns>
        public static LinkedList<T> GetLinkedList<T>(T item)
        {
            var list = LinkedListPool<T>.Get();
            list.AddLast(item);
            return list;
        }

        /// <summary>
        /// 从对象池获取带初始集合的 LinkedList 实例
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="collection">用于初始化的集合</param>
        /// <returns>包含指定集合元素的 LinkedList 实例</returns>
        public static LinkedList<T> GetLinkedList<T>(IEnumerable<T> collection)
        {
            var list = LinkedListPool<T>.Get();
            foreach (var item in collection)
            {
                list.AddLast(item);
            }
            return list;
        }

        /// <summary>
        /// 将 LinkedList 回收到对象池
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="toRelease">待回收的 LinkedList</param>
        public static void ReleaseLinkedList<T>(LinkedList<T> toRelease)
        {
            LinkedListPool<T>.Release(toRelease);
        }

        #endregion
    }

    /// <summary>
    /// 集合对象池扩展方法，提供便捷的 Release2Pool 扩展方法
    /// </summary>
    public static class CollectionPoolExtensions
    {
        /// <summary>
        /// 将 List 释放到对象池
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="self">待释放的 List</param>
        public static void Release2Pool<T>(this List<T> self)
        {
            CollectionPool.ReleaseList(self);
        }

        /// <summary>
        /// 将 Dictionary 释放到对象池
        /// </summary>
        /// <typeparam name="TKey">键类型</typeparam>
        /// <typeparam name="TValue">值类型</typeparam>
        /// <param name="self">待释放的 Dictionary</param>
        public static void Release2Pool<TKey, TValue>(this Dictionary<TKey, TValue> self)
        {
            CollectionPool.ReleaseDictionary(self);
        }

        /// <summary>
        /// 将 HashSet 释放到对象池
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="self">待释放的 HashSet</param>
        public static void Release2Pool<T>(this HashSet<T> self)
        {
            CollectionPool.ReleaseHashSet(self);
        }

        /// <summary>
        /// 将 Queue 释放到对象池
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="self">待释放的 Queue</param>
        public static void Release2Pool<T>(this Queue<T> self)
        {
            CollectionPool.ReleaseQueue(self);
        }

        /// <summary>
        /// 将 Stack 释放到对象池
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="self">待释放的 Stack</param>
        public static void Release2Pool<T>(this System.Collections.Generic.Stack<T> self)
        {
            CollectionPool.ReleaseStack(self);
        }

        /// <summary>
        /// 将 LinkedList 释放到对象池
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="self">待释放的 LinkedList</param>
        public static void Release2Pool<T>(this LinkedList<T> self)
        {
            CollectionPool.ReleaseLinkedList(self);
        }
    }
}
