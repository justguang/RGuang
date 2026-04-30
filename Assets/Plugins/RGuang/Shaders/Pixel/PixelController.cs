using System;
using DG.Tweening;
using RGuang.Attribute;
using UnityEngine;
using UnityEngine.UI;

namespace RGuang.IEffect
{
    /// <summary>
    /// 像素化特效
    /// Shader = [Shader Graphs/Pixel]
    /// </summary>
    public class PixelController : MonoBehaviour
    {
        [Header("像素化启用状态"), SerializeField] private bool m_enablePixel = false;
        [Header("像素化过程时长[秒]"), SerializeField] private float m_duration = 1.0f;
        [Header("像素化时的行数"), SerializeField] private int m_pixelRows = 50;
        [Header("像素化时的列数"), SerializeField] private int m_pixelColumns = 50;


        #region Shader PropertyID
        //像素化时行数
        private int m_pixelAmountRowsID = Shader.PropertyToID("_PixelAmountRows");
        //像素化时列数
        private int m_pixelAmountColumnsID = Shader.PropertyToID("_PixelAmountColumns");
        #endregion

        #region 目标【按顺序查找】
        //影响的目标
        private Image m_img;
        private SpriteRenderer m_spriteRender;
        private MeshRenderer m_render;
        #endregion

        [Space(20.0f)]
        //目标效果材质
        [SerializeField, ReadWriteInspector(Mode = Mode.InSpector)] private Material m_pixelMat;
        //目标默认材质
        [SerializeField, ReadWriteInspector(Mode = Mode.InSpector)] private Material m_defaultMat;
        
        //shader名
        private const string SHADER_NAME = "Shader Graphs/RGuang-Pixel";

        #region Unity Fun
        protected virtual void Awake()
        {
            FindTargetComponent();
            InstanceRes();
        }

        protected virtual void OnDestroy()
        {
            // 清理所有绑定到此对象的DOTween动画
            DOTween.Kill(this);
            SwitchMaterial2Default();
            DisposeRes();
        }

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            SetEnablePixel(m_enablePixel);
            SetDuration(m_duration);
            SetPixelRows(m_pixelRows);
            SetPixelColumns(m_pixelColumns);
        }
#endif
        #endregion

        #region Public Func
        /// <summary>
        /// 播放动画像素化（先完全像素化，再恢复到目标值）
        /// </summary>
        /// <param name="onFinishCallback">播放动画完毕后回调</param>
        public virtual void PlayPixel(Action onFinishCallback)
        {
            int endRows = GetPixelRows();
            int endColumns = GetPixelColumns();
            
            // 临时设置为最大像素化程度
            SetPixelRows(2000);
            SetPixelColumns(2000);
            SetEnablePixel(true);

            // 动画恢复到目标值
            DOTween.To(GetPixelRows, SetPixelRows, endRows, GetDuration() - 0.1f)
                .SetEase(Ease.InOutQuad)
                .OnUpdate(RefreshPixelRows)
                .SetAutoKill(true)
                .SetTarget(this);
                
            DOTween.To(GetPixelColumns, SetPixelColumns, endColumns, GetDuration())
                .SetEase(Ease.InOutQuad)
                .OnUpdate(RefreshPixelColumns)
                .OnComplete(() => onFinishCallback?.Invoke())
                .SetAutoKill(true)
                .SetTarget(this);
        }

        /// <summary>
        /// 设置像素化启用状态【true启用，false禁用】
        /// </summary>
        /// <param name="newEnable"></param>
        public virtual void SetEnablePixel(bool newEnable)
        {
            m_enablePixel = newEnable;
            if (m_enablePixel)
            {
                SwitchMaterial2Pixel();
            }
            else
            {
                SwitchMaterial2Default();
            }
        }

        /// <summary>
        /// 设置像素化时长【秒】
        /// </summary>
        /// <param name="newDuration"></param>
        public virtual void SetDuration(float newDuration)
        {
            m_duration = Mathf.Max(newDuration, 0.0f);
        }

        /// <summary>
        /// 设置像素行数
        /// </summary>
        /// <param name="newRows"></param>
        public virtual void SetPixelRows(int newRows)
        {
            m_pixelRows = Mathf.Max(newRows, 1);
            RefreshPixelRows();
        }

        /// <summary>
        /// 设置像素列数
        /// </summary>
        /// <param name="newColumns"></param>
        public virtual void SetPixelColumns(int newColumns)
        {
            m_pixelColumns = Mathf.Max(newColumns, 1);
            RefreshPixelColumns();
        }

        /// <summary>
        /// 获取像素化启用状态
        /// </summary>
        /// <returns></returns>
        public virtual bool GetEnablePixel() => m_enablePixel;

        /// <summary>
        /// 获取像素化动画时长【秒】
        /// </summary>
        /// <returns></returns>
        public virtual float GetDuration() => m_duration;

        /// <summary>
        /// 获取像素行数
        /// </summary>
        /// <returns></returns>
        public virtual int GetPixelRows() => m_pixelRows;

        /// <summary>
        /// 获取像素列数
        /// </summary>
        /// <returns></returns>
        public virtual int GetPixelColumns() => m_pixelColumns;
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

        protected void SwitchMaterial2Pixel()
        {
            if (m_pixelMat == null)
            {
                Debug.LogWarning($"[{gameObject.name}] Pixel material is null, cannot switch to pixel mode.");
                return;
            }

            if (m_img != null)
            {
                m_img.material = m_pixelMat;
            }
            else if (m_spriteRender != null)
            {
                m_spriteRender.material = m_pixelMat;
            }
            else if (m_render != null)
            {
                m_render.material = m_pixelMat;
            }
        }

        protected void RefreshPixelRows()
        {
            if (m_pixelMat != null) m_pixelMat.SetFloat(m_pixelAmountRowsID, GetPixelRows());
        }

        protected void RefreshPixelColumns()
        {
            if (m_pixelMat != null) m_pixelMat.SetFloat(m_pixelAmountColumnsID, GetPixelColumns());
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

            m_pixelMat = new Material(shader);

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

            RefreshPixelRows();
            RefreshPixelColumns();
        }

        protected void DisposeRes()
        {
            if (m_pixelMat != null)
            {
#if UNITY_EDITOR
                DestroyImmediate(m_pixelMat, true);
#else
                Destroy(m_pixelMat);
#endif
            }
            m_pixelMat = null;
        }
        #endregion
    }

}
