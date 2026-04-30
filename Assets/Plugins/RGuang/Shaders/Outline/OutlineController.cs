using System;
using RGuang.Attribute;
using UnityEngine;
using UnityEngine.UI;

namespace RGuang.IEffect
{
    /// <summary>
    /// 描边效果
    /// </summary>
    public class OutlineController : MonoBehaviour
    {
        [Header("描边效果的启用状态"), SerializeField] private bool m_enableOutline = false;
        [Header("描边颜色"), SerializeField] private Color m_outlineColor = Color.black;
        [Header("描边Left大小"), SerializeField, Range(0.0f, 0.10f)] private float m_outlineLeft = 0.0f;
        [Header("描边Right大小"), SerializeField, Range(0.0f, 0.10f)] private float m_outlineRight = 0.0f;
        [Header("描边Top大小"), SerializeField, Range(0.0f, 0.10f)] private float m_outlineTop = 0.0f;
        [Header("描边Bottom大小"), SerializeField, Range(0.0f, 0.10f)] private float m_outlineBottom = 0.0f;

        #region Shader PropertyID
        private int m_outlineColorID = Shader.PropertyToID("_OutlineColor");
        private int m_outlineLeftID = Shader.PropertyToID("_OutlineLeft");
        private int m_outlineRightID = Shader.PropertyToID("_OutlineRight");
        private int m_outlineTopID = Shader.PropertyToID("_OutlineTop");
        private int m_outlineBottomID = Shader.PropertyToID("_OutlineBottom");
        #endregion

        #region 目标【按顺序查找】
        private Image m_img;
        private SpriteRenderer m_spriteRender;
        private MeshRenderer m_render;
        #endregion


        [Space(20.0f)]
        //描边材质
        [SerializeField, ReadWriteInspector(Mode = Mode.InSpector)] private Material m_outlineMat;
        //存储目标默认材质
        [SerializeField, ReadWriteInspector(Mode = Mode.InSpector)] private Material m_defaultMat;
        //shader名
        private const string SHADER_NAME = "Shader Graphs/RGuang-Outline";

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
            SetEnableOutline(m_enableOutline);
            SetOutlineColor(m_outlineColor);
            SetOutlineLeft(m_outlineLeft);
            SetOutlineRight(m_outlineRight);
            SetOutlineTop(m_outlineTop);
            SetOutlineBottom(m_outlineBottom);
        }
#endif
        #endregion


        #region Public Func
        /// <summary>
        /// 获取描边效果的启用状态【true启用】
        /// </summary>
        /// <returns></returns>
        public virtual bool GetEnableOutline() => m_enableOutline;

        public virtual void SetEnableOutline(bool enableOutline)
        {
            m_enableOutline = enableOutline;
            if (m_enableOutline)
            {
                SwitchMaterial2Outline();
            }
            else
            {
                SwitchMaterial2Default();
            }
        }

        public virtual Color GetOutlineColor() => m_outlineColor;

        public virtual void SetOutlineColor(Color outlineColor)
        {
            m_outlineColor = outlineColor;
            RefreshOutlineColor();
        }

        public virtual float GetOutlineLeft() => m_outlineLeft;

        public virtual void SetOutlineLeft(float outlineLeft)
        {
            m_outlineLeft = Mathf.Clamp(outlineLeft, 0.0f, 0.10f);
            RefreshOutlineScale();
        }

        public virtual float GetOutlineRight() => m_outlineRight;

        public virtual void SetOutlineRight(float outlineRight)
        {
            m_outlineRight = Mathf.Clamp(outlineRight, 0.0f, 0.10f);
            RefreshOutlineScale();
        }

        public virtual float GetOutlineTop() => m_outlineTop;

        public virtual void SetOutlineTop(float outlineTop)
        {
            m_outlineTop = Mathf.Clamp(outlineTop, 0.0f, 0.10f);
            RefreshOutlineScale();
        }

        public virtual float GetOutlineBottom() => m_outlineBottom;

        public virtual void SetOutlineBottom(float outlineBottom)
        {
            m_outlineBottom = Mathf.Clamp(outlineBottom, 0.0f, 0.10f);
            RefreshOutlineScale();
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

        protected void SwitchMaterial2Default()
        {
            if (m_defaultMat == null) return;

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

        protected void SwitchMaterial2Outline()
        {
            if (m_outlineMat == null)
            {
                Debug.LogWarning($"[{gameObject.name}] Outline material is null, cannot switch to outline mode.");
                return;
            }

            if (m_img != null)
            {
                m_img.material = m_outlineMat;
            }
            else if (m_spriteRender != null)
            {
                m_spriteRender.material = m_outlineMat;
            }
            else if (m_render != null)
            {
                m_render.material = m_outlineMat;
            }
        }

        protected void RefreshOutlineScale()
        {
            if (m_outlineMat != null)
            {
                m_outlineMat.SetFloat(m_outlineLeftID, GetOutlineLeft());
                m_outlineMat.SetFloat(m_outlineRightID, GetOutlineRight());
                m_outlineMat.SetFloat(m_outlineTopID, GetOutlineTop());
                m_outlineMat.SetFloat(m_outlineBottomID, GetOutlineBottom());
            }
        }

        protected void RefreshOutlineColor()
        {
            if (m_outlineMat != null) m_outlineMat.SetColor(m_outlineColorID, GetOutlineColor());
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

            m_outlineMat = new Material(shader);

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

            RefreshOutlineColor();
            RefreshOutlineScale();
        }

        protected void DisposeRes()
        {
            if (m_outlineMat != null)
            {
#if UNITY_EDITOR
                DestroyImmediate(m_outlineMat, true);
#else
                Destroy(m_outlineMat);
#endif
            }
            m_outlineMat = null;
        }
        #endregion
    }
}
