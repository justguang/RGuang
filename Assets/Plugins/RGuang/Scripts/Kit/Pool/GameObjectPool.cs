#if UNITY_2019_3_OR_NEWER
using System;
using System.Collections.Generic;
using UnityEngine;
using System.Collections.Concurrent;
using System.Collections;


#if UNITY_EDITOR
using UnityEditor;
#endif


namespace RGuang.Kit
{
    /// <summary>
    /// 用于Unity的对象池
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameObjectPool : MonoBehaviour
    {
        /// <summary>
        /// 默认容量
        /// </summary>
        public const int DefaultCapacity = 30;
        public const int MinCapacity = 3;
        public const int MaxCapacity = 1000;
        /// <summary>
        /// 默认自动释放闲置对象时间【秒】
        /// </summary>
        public const int DefaultReleaseInterval = 600;
        public const int MinReleaseInterval = 0;
        public const int MaxReleaseInterval = 7200;


        #region ---  Properties  ---
        private List<GameObjectPoolHelper> m_idlePool = new();
        private List<GameObjectPoolHelper> m_usePool = new();

        public string PoolName { get => m_poolName; private set => m_poolName = value; }
        [SerializeField] private string m_poolName;
        public GameObject Prefab { get => m_prefab; private set => m_prefab = value; }
        [SerializeField] private GameObject m_prefab;
        public int ConfigCapacity { get => m_configCapacity; private set => m_configCapacity = value; }
        [SerializeField, Range(GameObjectPool.MinCapacity, GameObjectPool.MaxCapacity)] private int m_configCapacity;
        public bool EnableAutoReleaseIdle { get => m_enableAutoReleaseIdle; private set => m_enableAutoReleaseIdle = value; }
        [SerializeField] private bool m_enableAutoReleaseIdle = false;
        public int ReleaseIdleInterval { get => m_releaseIdleInterval; private set => m_releaseIdleInterval = value; }//释放闲置资源间隔【秒】
        [SerializeField, Range(GameObjectPool.MinReleaseInterval, GameObjectPool.MaxReleaseInterval)] private int m_releaseIdleInterval = 0;
        public int ReleaseIdleCount { get; private set; }//释放闲置数量
        public int CreatedCount { get; private set; }//创建数量
        public int IdleCount { get => m_idlePool.Count; }//闲置数量
        public int UseCount { get => m_usePool.Count; }//使用数量
        public int OverflowCount { get; private set; }//溢出数量
        public long CreatedPoolTime { get; private set; }//创建对象池时间
        public long LastCreatedObjTime { get; private set; }//最后创建对象时间
        public long LastSpawnObjTime { get; private set; }//最后Spawn对象时间
        public long LastUnSpawnObjTime { get; private set; }//最后UnSpawn对象时间

        private float m_timer;
        private bool m_Initialized;//是否已初始化
        #endregion

        private void Awake()
        {
            if (this.Prefab != null)
            {
                this.PoolName ??= Prefab.name;
                InitPool(this.Prefab, this.PoolName, this.ConfigCapacity, this.EnableAutoReleaseIdle, this.ReleaseIdleInterval);
            }
        }

        private void Update()
        {
            if (m_Initialized == false) return;
            if (EnableAutoReleaseIdle == false) return;
            if (ReleaseIdleInterval <= 0) return;

            m_timer += Time.deltaTime;
            if (m_timer >= ReleaseIdleInterval)
            {
                m_timer -= ReleaseIdleInterval;
                ReleaseIdle();
            }

        }


        private void OnDestroy()
        {
            DisposePool();
        }

        #region --- Init/Dispose ---
        /// <summary>
        /// 
        /// </summary>
        /// <param name="prefab">对象预制体</param>
        /// <param name="poolName">对象池名</param>
        /// <param name="poolCapacity">对象池容量</param>
        /// <param name="enableAutoReleaseIdle">[true]自动释放闲置对象</param>
        /// <param name="releaseIdleInterval">释放闲置资源间隔【秒】</param>
        /// <returns></returns>
        public GameObjectPool InitPool(
            GameObject prefab,
            string poolName = null,
            int poolCapacity = DefaultCapacity,
            bool enableAutoReleaseIdle = false,
            int releaseIdleInterval = 0)
        {
            if (m_Initialized)
            {
#if UNITY_EDITOR
                Debug.LogWarning($"重复Init！[{PoolName}]对象池已初始化。");
#endif
                return this;
            }

            if (prefab == null)
            {
                throw new Exception("初始化对象池失败！预制体为空。");
            }

            Prefab = prefab;
            if (string.IsNullOrWhiteSpace(poolName)) PoolName = Prefab.name;
            else PoolName = poolName;

            ConfigCapacity = poolCapacity > 0 ? poolCapacity : DefaultCapacity;
            EnableAutoReleaseIdle = enableAutoReleaseIdle;
            if (EnableAutoReleaseIdle)
            {
                ReleaseIdleInterval = releaseIdleInterval > 0 ? releaseIdleInterval : DefaultReleaseInterval;
            }

            m_idlePool = new(ConfigCapacity);
            m_usePool = new(ConfigCapacity);

            ReleaseIdleCount = 0;
            CreatedCount = 0;
            OverflowCount = 0;
            CreatedPoolTime = DateTime.UtcNow.ToLocalTime().Ticks;
            LastCreatedObjTime = CreatedPoolTime;
            LastSpawnObjTime = CreatedPoolTime;
            LastUnSpawnObjTime = CreatedPoolTime;

            m_Initialized = true;
            return this;
        }

        public void InitPool()
        {
            InitPool(this.Prefab, string.Empty, this.ConfigCapacity, this.EnableAutoReleaseIdle, this.ReleaseIdleInterval);
        }

        public void DisposePool()
        {
            if (m_Initialized)
            {
                m_Initialized = false;

                List<GameObjectPoolHelper> lst = new(IdleCount + UseCount);
                if (m_idlePool.Count > 0)
                {
                    lock (m_idlePool)
                    {
                        if (m_idlePool.Count > 0)
                        {
                            lst.AddRange(m_idlePool.ToArray());
                            m_idlePool.Clear();
                        }
                    }
                }
                if (m_usePool.Count > 0)
                {
                    lock (m_usePool)
                    {
                        if (m_usePool.Count > 0)
                        {
                            lst.AddRange(m_usePool.ToArray());
                            m_usePool.Clear();
                        }
                    }
                }

                for (int i = lst.Count - 1; i >= 0; i--)
                {
                    var obj = lst[i];
                    lst.RemoveAt(i);
                    GameObject.Destroy(obj.gameObject);
                }
            }
            else
            {
#if UNITY_EDITOR
                Debug.LogWarning($"对象池重复Dispose！[{PoolName}]对象池已释放。");
#endif
            }
        }

        /// <summary>
        /// 调用此方法可手动释放一次超时闲置对象
        /// </summary>
        public void CheckReleaseIdle() => ReleaseIdle();
        #endregion


        #region --- Private Function ---
        private void ReleaseIdle()
        {
            if (m_idlePool.Count > 0)
            {
                long now = DateTime.UtcNow.ToLocalTime().Ticks;
                lock (m_idlePool)
                {
                    if (m_idlePool.Count > 0)
                    {
                        for (int i = m_idlePool.Count - 1; i >= 0; i--)
                        {
                            var info = m_idlePool[i];
                            if (now - info.LastUnSpawnTime >= ReleaseIdleInterval)
                            {
                                m_idlePool.RemoveAt(i);
                                GameObject.Destroy(info.gameObject);
                            }
                        }
                    }
                }
            }
        }


        private GameObject InstantiateObj => GameObject.Instantiate(Prefab, transform);
        private GameObjectPoolHelper CreateObj()
        {
            var copy = InstantiateObj;
            GameObjectPoolHelper objInfo = CheckGameObjectPoolInfo(copy);
            copy.SetActive(false);
            CreatedCount++;
            LastCreatedObjTime = DateTime.UtcNow.ToLocalTime().Ticks;
            return objInfo;
        }
        private GameObjectPoolHelper CheckGameObjectPoolInfo(GameObject obj)
        {
            obj.TryGetComponent<GameObjectPoolHelper>(out GameObjectPoolHelper info);
            if (info == null)
            {
                info = obj.AddComponent<GameObjectPoolHelper>();
                info.PoolName = this.PoolName;
                info.CreatedTime = DateTime.UtcNow.ToLocalTime().Ticks;
                info.UseCounter = 0;
                info.LastUnSpawnTime = DateTime.UtcNow.ToLocalTime().Ticks;
                info.E_OnDestroy += OnEvtObjectDestroy;
            }
            return info;
        }
        private void CheckDelUsePool(GameObjectPoolHelper info)
        {
            int idx = m_usePool.IndexOf(info);
            if (idx != -1)
            {
                lock (m_usePool)
                {
                    int _ = m_usePool.IndexOf(info);
                    if (_ != -1)
                    {
                        m_usePool.RemoveAt(_);
                    }

                }
            }
        }
        private void CheckDelIdlePool(GameObjectPoolHelper info)
        {
            int idx = m_idlePool.IndexOf(info);
            if (idx != -1)
            {
                lock (m_idlePool)
                {
                    int _ = m_idlePool.IndexOf(info);
                    if (_ != -1)
                    {
                        m_idlePool.RemoveAt(_);
                    }

                }
            }
        }

        private IEnumerable AsyncAvailableObject(Action<GameObject> callback)
        {
            GameObjectPoolHelper obj = null;
            if (m_idlePool.Count > 0)
            {
                lock (m_idlePool)
                {
                    if (m_idlePool.Count > 0)
                    {
                        obj = m_idlePool[0];
                        m_idlePool.RemoveAt(0);
                    }

                }
            }

            yield return null;
            if (obj == null)
            {
                var copy = InstantiateObj;
                yield return null;
                obj = CheckGameObjectPoolInfo(copy);
                yield return null;
                copy.SetActive(false);
                CreatedCount++;
                LastCreatedObjTime = DateTime.UtcNow.ToLocalTime().Ticks;
                lock (m_usePool) { m_usePool.Add(obj); }
            }

            obj.UseCounter++;
            LastSpawnObjTime = DateTime.UtcNow.ToLocalTime().Ticks;
            obj.LastSpawnTime = DateTime.UtcNow.ToLocalTime().Ticks;

            callback?.Invoke(obj.gameObject);
        }

        private GameObject AvailableObject()
        {
            GameObjectPoolHelper obj = null;

            if (m_idlePool.Count > 0)
            {
                lock (m_idlePool)
                {
                    if (m_idlePool.Count > 0)
                    {
                        obj = m_idlePool[0];
                        m_idlePool.RemoveAt(0);
                    }
                }
            }

            if (obj == null) obj = CreateObj();

            lock (m_usePool) { m_usePool.Add(obj); }

            obj.UseCounter++;
            LastSpawnObjTime = DateTime.UtcNow.ToLocalTime().Ticks;
            obj.LastSpawnTime = DateTime.UtcNow.ToLocalTime().Ticks;
            return obj.gameObject;
        }
        private void OnEvtObjectDestroy(GameObjectPoolHelper info)
        {
            CheckDelUsePool(info);
            CheckDelIdlePool(info);
            this.ReleaseIdleCount++;
            info.E_OnDestroy -= OnEvtObjectDestroy;
        }
        #endregion


        #region --- Spawn、UnSpawn ---
        /// <summary>
        /// 取一个可用对象
        /// </summary>
        /// <param name="callback">获取成功后回调</param>
        public void AsyncSpawn(Action<GameObject> callback)
        {
            if (m_Initialized == false) throw new Exception($"对象池[{PoolName}] 未初始化");

            StartCoroutine(nameof(AsyncAvailableObject), callback);
        }
        public GameObject Spawn(Vector3? pos = null, Quaternion? rot = null, Vector3? localScale = null, bool active = true, Transform parent = null)
        {
            if (m_Initialized == false) throw new Exception($"对象池[{PoolName}] 未初始化");

            pos ??= Vector3.zero;
            rot ??= Quaternion.identity;
            localScale ??= Vector3.one;
            parent ??= transform;

            GameObject obj = AvailableObject();
            if (obj.transform.parent.Equals(parent) == false) obj.transform.SetParent(parent);
            if (obj.activeSelf != active) obj.SetActive(active);

            obj.transform.localPosition = pos.Value;
            obj.transform.localRotation = rot.Value;
            obj.transform.localScale = localScale.Value;
            return obj;
        }

        /// <summary>
        /// 回收
        /// </summary>
        /// <param name="obj"></param>
        /// <exception cref="Exception">可能重复回收</exception>
        public void UnSpawn(GameObject obj)
        {
            if (obj == null) return;
            if (m_Initialized == false)
            {
                GameObject.Destroy(obj);
                Debug.LogWarning($"对象池[{PoolName}] 未初始化，销毁对象{obj}");
                return;
            }

            GameObjectPoolHelper info = CheckGameObjectPoolInfo(obj);
            if (obj.activeSelf) obj.SetActive(false);
            obj.transform.SetParent(transform);

            info.LastUnSpawnTime = DateTime.UtcNow.ToLocalTime().Ticks;
            CheckDelUsePool(info);

            if (m_idlePool.Contains(info))
            {
                throw new Exception($"对象池[{PoolName}] 重复回收对象{obj}");
            }

            if ((IdleCount + UseCount) >= ConfigCapacity)
            {
                OverflowCount++;
                GameObject.Destroy(obj);
            }
            else
            {
                lock (m_idlePool) { m_idlePool.Add(info); }
            }

            LastUnSpawnObjTime = info.LastUnSpawnTime;
        }

        #endregion



    }


    /**  -------------------     Editor     ---------------------  */

#if UNITY_EDITOR
    [CustomEditor(typeof(GameObjectPool))]
    internal sealed class GameObjectPoolInspector : UnityEditor.Editor
    {
        private SerializedProperty m_poolName;
        private SerializedProperty m_prefab;
        private SerializedProperty m_capacity;
        private SerializedProperty m_enableAutoReleaseIdle;
        private SerializedProperty m_releaseIdleInterval;

        private readonly GUIContent label_poolName = new GUIContent("池子名");
        private readonly GUIContent label_prefab = new GUIContent("预制体");
        private readonly GUIContent label_capacity = new GUIContent("配置容量");
        private readonly GUIContent label_enableReleaseIdle = new GUIContent("启动自动释放闲置对象");
        private readonly GUIContent label_releaseIdleInterval = new GUIContent("释放闲置间隔(秒)");

        private readonly GUIStyle style_defaultTxt = new GUIStyle();
        private readonly GUIStyle style_createdCount = new GUIStyle();
        private readonly GUIStyle style_overflowCount = new GUIStyle();
        private readonly GUIStyle style_usingCount = new GUIStyle();
        private readonly GUIStyle style_IdleCount = new GUIStyle();

        public override void OnInspectorGUI()
        {
            //base.OnInspectorGUI();
            serializedObject.Update();

            GameObjectPool t = (GameObjectPool)target;

            EditorGUI.BeginDisabledGroup(EditorApplication.isPlayingOrWillChangePlaymode);
            {
                EditorGUILayout.PropertyField(m_poolName, label_poolName);
                EditorGUILayout.PropertyField(m_prefab, label_prefab);
                EditorGUILayout.PropertyField(m_capacity, label_capacity);
                EditorGUILayout.LabelField($"对象池创建时间: {new DateTime(t.CreatedPoolTime)}");

                EditorGUILayout.Space(7);
                EditorGUILayout.PropertyField(m_enableAutoReleaseIdle, label_enableReleaseIdle);
                if (t.EnableAutoReleaseIdle == true)
                {
                    EditorGUILayout.PropertyField(m_releaseIdleInterval, label_releaseIdleInterval);
                }
                EditorGUILayout.LabelField($"释放闲置的资源数: {t.ReleaseIdleCount}");

                EditorGUILayout.Space(7);
                EditorGUILayout.LabelField($"已创建数量: {t.CreatedCount}", style_createdCount);
                EditorGUILayout.LabelField($"闲置数量: {t.IdleCount}", style_IdleCount);
                EditorGUILayout.LabelField($"正在使用数量: {t.UseCount}", style_usingCount);
                EditorGUILayout.LabelField($"溢出数量: {t.OverflowCount}", style_overflowCount);

                EditorGUILayout.Space(7);
                EditorGUILayout.LabelField($"上一次创建对象时间: {new DateTime(t.LastCreatedObjTime)}");
                EditorGUILayout.LabelField($"上一次取用对象时间: {new DateTime(t.LastSpawnObjTime)}");
                EditorGUILayout.LabelField($"上一次回收对象时间: {new DateTime(t.LastUnSpawnObjTime)}");
            }
            EditorGUI.EndDisabledGroup();

            serializedObject.ApplyModifiedProperties();
            //Repaint();
        }


        private void OnEnable()
        {
            m_poolName = serializedObject.FindProperty("m_poolName");
            m_prefab = serializedObject.FindProperty("m_prefab");
            m_capacity = serializedObject.FindProperty("m_configCapacity");
            m_enableAutoReleaseIdle = serializedObject.FindProperty("m_enableAutoReleaseIdle");
            m_releaseIdleInterval = serializedObject.FindProperty("m_releaseIdleInterval");

            /** -- Label -- */
            //style_createdCount.normal.textColor = new Color(0.80f, 0.30f, 0.30f);//Red
            //style_createdCount.normal.textColor = new Color(0.30f, 0.80f, 0.30f);//Green
            //style_createdCount.normal.textColor = new Color(0.30f, 0.30f, 0.80f);//Blue
            //style_createdCount.normal.textColor = new Color(0.60f, 0.60f, 0.0f);//DarkYellow
            //style_createdCount.normal.textColor = new Color(0.0f, 0.60f, 0.60f);//DarkCyan
            style_defaultTxt.normal.textColor = Color.white;
            style_defaultTxt.fontSize = 13;
            style_createdCount.normal.textColor = Color.white;
            style_createdCount.fontSize = 13;
            style_overflowCount.normal.textColor = new Color(0.60f, 0.60f, 0.0f);
            style_overflowCount.fontSize = 13;
            style_usingCount.normal.textColor = new Color(0.0f, 0.60f, 0.60f);
            style_usingCount.fontSize = 13;
            style_IdleCount.normal.textColor = new Color(0.30f, 0.80f, 0.30f);
            style_IdleCount.fontSize = 13;

        }
    }
#endif


#endif

}


