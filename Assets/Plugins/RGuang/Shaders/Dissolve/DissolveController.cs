using System;
using DG.Tweening;
using RGuang.Attribute;
using UnityEngine;
using UnityEngine.UI;

namespace RGuang.IEffect
{
    /// <summary>
    /// 溶解特效
    /// Shader = [Shader Graphs/Dissolve]
    /// </summary>
    public class DissolveController : MonoBehaviour
    {
        [Header("启用溶解特效的状态"), SerializeField] private bool m_enableDissolve = false;
        [Header("溶解时长[秒]"), SerializeField] private float m_duration = 1.5f;
        [Header("溶解噪点"), SerializeField] private float m_dissolvePoint = 70.0f;
        [Header("单个溶解点大小"), SerializeField, Range(0.0f, 1.0f)] private float m_dissolveScale = 0.010f;
        [Header("溶解出的颜色"), SerializeField] private Color m_dissolveColor = Color.gray;

        #region Shader PropertyID
        //溶解进度【0~1】0=完全显示，1=完全溶解
        private int m_dissolveValueID = Shader.PropertyToID("_DissolveValue");
        //溶解噪点
        private int m_noiseScaleID = Shader.PropertyToID("_NoiseScale");
        //溶解面积，单个溶解点大小【0~1】
        private int m_dissolveScaleID = Shader.PropertyToID("_DissolveScale");
        //溶解出的颜色
        private int m_dissolveColorID = Shader.PropertyToID("_Color");
        #endregion

        private float m_dissolveValue;//当前溶解进度

        #region 目标【按顺序查找】
        private Image m_img;
        private SpriteRenderer m_spriteRender;
        private MeshRenderer m_render;
        #endregion

        [Space(20.0f)]
        //溶解材质
        [SerializeField, ReadWriteInspector(Mode = Mode.InSpector)] private Material m_dissolveMat;
        //存储目标对象默认材质
        [SerializeField, ReadWriteInspector(Mode = Mode.InSpector)] private Material m_defaultMat;
        //材质用的shader名
        private const string SHADER_NAME = "Shader Graphs/RGuang-Dissolve";


        #region Unity Func
        protected virtual void Awake()
        {
            FindTargetComponent();
            InstanceRes();
        }

        protected virtual void OnDestroy()
        {
            // 清理所有DOTween动画
            DOTween.Kill(this);
            SwitchMaterial2Default();
            DisposeRes();
        }


#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            SetDissolveDuration(m_duration);
            SetEnableDissolve(m_enableDissolve);
            SetDissolvePoint(m_dissolvePoint);
            SetDissolveScale(m_dissolveScale);
            SetDissolveColor(m_dissolveColor);
        }
#endif
        #endregion


        #region Public Func
        /// <summary>
        /// 溶解（从显示到完全溶解）
        /// </summary>
        /// <param name="onFinishCallback">溶解完成后的回调</param>
        public virtual void PlayDissolve(Action onFinishCallback)
        {
            SetterLerpValue(1.0f);
            SetEnableDissolve(true);
            DOTween.To(GetterLerpValue, SetterLerpValue, 0.0f, GetDissolveDuration())
                .SetEase(Ease.InOutQuad)
                .OnUpdate(OnLerpUpdate)
                .OnComplete(() => onFinishCallback?.Invoke())
                .SetAutoKill(true)
                .SetTarget(this);
        }

        /// <summary>
        /// 反向溶解（从溶解到显示）
        /// </summary>
        /// <param name="onFinishCallback">反向溶解完成后的回调</param>
        public virtual void PlayUnDissolve(Action onFinishCallback)
        {
            SetterLerpValue(0.0f);
            SetEnableDissolve(true);
            DOTween.To(GetterLerpValue, SetterLerpValue, 1.0f, GetDissolveDuration())
                .SetEase(Ease.InOutQuad)
                .OnUpdate(OnLerpUpdate)
                .OnComplete(() => onFinishCallback?.Invoke())
                .SetAutoKill(true)
                .SetTarget(this);
        }

        #region Public Getter
        /// <summary>
        /// 获取溶解启用状态【true启用】
        /// </summary>
        /// <returns></returns>
        public virtual bool GetEnableDissolve() => m_enableDissolve;
        /// <summary>
        /// 获取溶解出的颜色
        /// </summary>
        /// <returns></returns>
        public virtual Color GetDissolveColor() => m_dissolveColor;
        /// <summary>
        /// 获取单个溶解点的大小
        /// </summary>
        /// <returns></returns>
        public virtual float GetDissolveScale() => m_dissolveScale;
        /// <summary>
        /// 获取溶解噪点
        /// </summary>
        /// <returns></returns>
        public virtual float GetDissolvePoint() => m_dissolvePoint;
        /// <summary>
        /// 获取溶解时长【秒】
        /// </summary>
        /// <returns></returns>
        public virtual float GetDissolveDuration() => m_duration;
        #endregion

        #region Public Setter
        public virtual void SetEnableDissolve(bool enableDissolve)
        {
            m_enableDissolve = enableDissolve;
            if (m_enableDissolve)
            {
                SwitchMaterial2Dissolve();
            }
            else
            {
                SwitchMaterial2Default();
            }
        }
        /// <summary>
        /// 设置溶解出的颜色
        /// </summary>
        /// <param name="newDissolveColor"></param>
        public virtual void SetDissolveColor(Color newDissolveColor)
        {
            m_dissolveColor = newDissolveColor;
            RefreshDissolveColor();
        }
        /// <summary>
        /// 设置单个溶解点的大小
        /// </summary>
        /// <param name="newDissolveScale">大小【0~1】</param>
        public virtual void SetDissolveScale(float newDissolveScale)
        {
            m_dissolveScale = Mathf.Clamp01(newDissolveScale);
            RefreshDissolveScale();
        }
        /// <summary>
        /// 设置溶解噪点数
        /// </summary>
        /// <param name="newDissolvePoint">噪点数【0~max】</param>
        public virtual void SetDissolvePoint(float newDissolvePoint)
        {
            m_dissolvePoint = Mathf.Max(newDissolvePoint, 0.0f);
            RefreshNoiseScale();
        }
        /// <summary>
        /// 设置溶解总时长【秒】
        /// </summary>
        /// <param name="newDissolveDuration">时长【0~max】</param>
        public virtual void SetDissolveDuration(float newDissolveDuration) => m_duration = Mathf.Max(newDissolveDuration, 0);
        #endregion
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

        protected void SwitchMaterial2Dissolve()
        {
            if (m_dissolveMat == null)
            {
                Debug.LogWarning($"[{gameObject.name}] Dissolve material is null, cannot switch to dissolve mode.");
                return;
            }

            if (m_img != null)
            {
                m_img.material = m_dissolveMat;
            }
            else if (m_spriteRender != null)
            {
                m_spriteRender.material = m_dissolveMat;
            }
            else if (m_render != null)
            {
                m_render.material = m_dissolveMat;
            }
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

        protected void RefreshDissolveColor()
        {
            if (m_dissolveMat != null) m_dissolveMat.SetColor(m_dissolveColorID, GetDissolveColor());
        }

        protected void RefreshNoiseScale()
        {
            if (m_dissolveMat != null) m_dissolveMat.SetFloat(m_noiseScaleID, GetDissolvePoint());
        }

        protected void RefreshDissolveScale()
        {
            if (m_dissolveMat != null) m_dissolveMat.SetFloat(m_dissolveScaleID, GetDissolveScale());
        }

        protected void ResetDissolveValue()
        {
            SetterLerpValue(1.0f);
            OnLerpUpdate();
        }

        protected void OnLerpUpdate()
        {
            if (m_dissolveMat != null) m_dissolveMat.SetFloat(m_dissolveValueID, GetterLerpValue());
        }

        protected float GetterLerpValue() => m_dissolveValue;
        protected void SetterLerpValue(float newValue) => m_dissolveValue = Mathf.Clamp01(newValue);
        #endregion


        #region Res Mgr
        protected void DisposeRes()
        {
            if (m_dissolveMat != null)
            {
#if UNITY_EDITOR
                DestroyImmediate(m_dissolveMat, true);
#else
                Destroy(m_dissolveMat);
#endif
            }
            m_dissolveMat = null;
        }

        protected void InstanceRes()
        {
            DisposeRes();

            Shader shader = Shader.Find(SHADER_NAME);
            if (shader == null)
            {
                Debug.LogError($"[{gameObject.name}] Cannot find shader: {SHADER_NAME}. Please ensure the shader is imported correctly.");
                return;
            }

            m_dissolveMat = new Material(shader);

            // 保存默认材质引用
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

            ResetDissolveValue();
            RefreshDissolveColor();
            RefreshNoiseScale();
            RefreshDissolveScale();
        }
        #endregion


    }

}
