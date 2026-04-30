using RGuang.Attribute;
using UnityEngine;
using UnityEngine.UI;

namespace RGuang.IEffect
{
    /// <summary>
    /// 旗帜飘扬特效
    /// </summary>
    public class FlagWaftController : MonoBehaviour
    {
        [Header("随风飘荡启用状态"), SerializeField] private bool m_enableFlagWaft = false;
        [Header("风速"), SerializeField] private float m_windSpeed = 0.50f;
        [Header("风大小"), SerializeField] private float m_windScale = 0.50f;
        [Header("风向"), SerializeField] private Vector2 m_windDir = new Vector2(1.0f, 0.0f);

        #region Shader PropertyID
        private int m_windSpeedID = Shader.PropertyToID("_WindSpeed");
        private int m_windScaleID = Shader.PropertyToID("_WindScale");
        private int m_windDirID = Shader.PropertyToID("_WindDirection");
        #endregion


        #region 目标【按顺序查找】
        //影响的目标
        private Image m_img;
        private SpriteRenderer m_spriteRender;
        private MeshRenderer m_render;
        #endregion


        [Space(20.0f)]
        //目标效果材质
        [SerializeField, ReadWriteInspector(Mode = Mode.InSpector)] private Material m_flagWaftMat;
        //目标默认材质
        [SerializeField, ReadWriteInspector(Mode = Mode.InSpector)] private Material m_defaultMat;
        //shader名
        private const string SHADER_NAME = "Shader Graphs/RGuang-FlagWaft";


        #region Unity Func
        protected virtual void Awake()
        {
            FindTargetComponent();
            InstanceRes();
        }

        protected virtual void OnDestroy()
        {
            SwitchMaterial2Default();
            DisposeRes();
        }

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            SetEnableFlagWaft(m_enableFlagWaft);
            SetWindSpeed(m_windSpeed);
            SetWindScale(m_windScale);
            SetWindDirection(m_windDir);
        }
#endif
        #endregion



        #region Public Getter
        /// <summary>
        /// 获取飘扬的启用状态【true启用】
        /// </summary>
        /// <returns></returns>
        public virtual bool GetEnableFlagWaft() => m_enableFlagWaft;
        /// <summary>
        /// 获取飘扬时的风速
        /// </summary>
        /// <returns></returns>
        public virtual float GetWindSpeed() => m_windSpeed;
        /// <summary>
        /// 获取飘扬时的风大小
        /// </summary>
        /// <returns></returns>
        public virtual float GetWindScale() => m_windScale;
        /// <summary>
        /// 获取飘扬时的风向
        /// </summary>
        /// <returns></returns>
        public virtual Vector2 GetWindDirection() => m_windDir;
        #endregion

        #region Public Setter
        /// <summary>
        /// 设置旗帜飘扬特效启用状态【true启用】
        /// </summary>
        /// <param name="enableFlagWaft"></param>
        public virtual void SetEnableFlagWaft(bool enableFlagWaft)
        {
            m_enableFlagWaft = enableFlagWaft;
            if (m_enableFlagWaft)
            {
                SwitchMaterial2FlagWaft();
            }
            else
            {
                SwitchMaterial2Default();
            }
        }
        /// <summary>
        /// 设置飘扬时的风速
        /// </summary>
        /// <param name="windSpeed"></param>
        public virtual void SetWindSpeed(float windSpeed)
        {
            m_windSpeed = Mathf.Max(windSpeed, 0.0f);
            RefreshWindSpeed();
        }
        /// <summary>
        /// 设置飘扬时的风大小
        /// </summary>
        /// <param name="windScale"></param>
        public virtual void SetWindScale(float windScale)
        {
            m_windScale = Mathf.Max(windScale, 0.0f);
            RefreshWindScale();
        }
        /// <summary>
        /// 设置飘扬时的风向
        /// </summary>
        /// <param name="windDirection"></param>
        public virtual void SetWindDirection(Vector2 windDirection)
        {
            m_windDir = windDirection;
            RefreshWindDirection();
        }
        #endregion


        #region Private Methods
        /// <summary>
        /// 查找目标渲染组件（按优先级：Image > SpriteRenderer > MeshRenderer）
        /// </summary>
        private void FindTargetComponent()
        {
            m_img = GetComponent<Image>();
            if (m_img != null) return;

            m_spriteRender = GetComponent<SpriteRenderer>();
            if (m_spriteRender != null) return;

            m_render = GetComponent<MeshRenderer>();
        }

        protected void RefreshWindSpeed()
        {
            if (m_flagWaftMat != null) m_flagWaftMat.SetFloat(m_windSpeedID, GetWindSpeed());
        }

        protected void RefreshWindScale()
        {
            if (m_flagWaftMat != null) m_flagWaftMat.SetFloat(m_windScaleID, GetWindScale());
        }

        protected void RefreshWindDirection()
        {
            if (m_flagWaftMat != null) m_flagWaftMat.SetVector(m_windDirID, GetWindDirection());
        }

        protected void SwitchMaterial2Default()
        {
            if (m_img != null)
            {
                m_img.material = m_defaultMat;
            }
            else if (m_spriteRender != null)
            {
                m_spriteRender.material = m_defaultMat;
            }
            else if (m_render != null)
            {
                m_render.material = m_defaultMat;
            }
        }

        protected void SwitchMaterial2FlagWaft()
        {
            if (m_flagWaftMat == null)
            {
                Debug.LogWarning($"[{gameObject.name}] FlagWaft material is null, cannot switch to flag waft mode.");
                return;
            }

            if (m_img != null)
            {
                m_img.material = m_flagWaftMat;
            }
            else if (m_spriteRender != null)
            {
                m_spriteRender.material = m_flagWaftMat;
            }
            else if (m_render != null)
            {
                m_render.material = m_flagWaftMat;
            }
        }
        #endregion


        #region Res Mgr
        protected void InstanceRes()
        {
            DisposeRes();

            Shader shader = Shader.Find(SHADER_NAME);
            if (shader == null)
            {
                Debug.LogError($"[{gameObject.name}] Cannot find shader: {SHADER_NAME}. Please ensure the shader is imported correctly.");
                return;
            }

            m_flagWaftMat = new Material(shader);

            if (m_img != null)
            {
                m_defaultMat = m_img.material;
            }
            else if (m_spriteRender != null)
            {
                m_defaultMat = m_spriteRender.material;
            }
            else if (m_render != null)
            {
                m_defaultMat = m_render.material;
            }

            RefreshWindDirection();
            RefreshWindScale();
            RefreshWindSpeed();
        }

        protected void DisposeRes()
        {
            if (m_flagWaftMat != null)
            {
#if UNITY_EDITOR
                DestroyImmediate(m_flagWaftMat, true);
#else
                Destroy(m_flagWaftMat);
#endif
            }
            m_flagWaftMat = null;
        }
        #endregion

    }

}
