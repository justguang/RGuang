using System;
using DG.Tweening;
using RGuang.Attribute;
using UnityEngine;
using UnityEngine.UI;

namespace RGuang.IEffect
{
    /// <summary>
    /// 受击特效
    /// Shader = [Shader Graphs/HitEffect]
    /// </summary>
    public class HitEffectController : MonoBehaviour
    {
        [Header("启用受击特效的状态"), SerializeField] private bool m_enableHitEfect = false;
        [Header("从当前效果缓动到目标效果的时长[秒]")]
        [SerializeField] private float m_duration = 0.150f;
        [Header("效果颜色")]
        [SerializeField] private Color m_color = Color.white;

        private int m_hitEffectAmountID = Shader.PropertyToID("_HitEffectAmount");
        private int m_hitEffectColorID = Shader.PropertyToID("_HitEffectColor");

        #region 目标【按顺序查找】
        //目标
        private Image m_img;
        private SpriteRenderer m_spriteRender;
        private MeshRenderer m_render;
        #endregion

        [Space(20.0f)]
        //目标效果材质
        [SerializeField, ReadWriteInspector(Mode = Mode.InSpector)] private Material m_hitEffectMat;
        //目标默认材质
        [SerializeField, ReadWriteInspector(Mode = Mode.InSpector)] private Material m_defaultMat;
        //shader名
        private const string SHADER_NAME = "Shader Graphs/RGuang-HitEffect";

        //效果动画进度
        private float m_lerpAmount;

        #region Unity Fun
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
            SetEnableHitEffect(m_enableHitEfect);
            SetHitEffecDuration(m_duration);
            SetColor(m_color);
        }
#endif
        #endregion


        #region Public Func
        /// <summary>
        /// 播放受击特效
        /// </summary>
        /// <param name="onFinishCalback">播放完毕后的回调</param>
        public virtual void PlayHitEffect(Action onFinishCalback)
        {
            SetterLerpValue(0.0f);
            SetEnableHitEffect(true);
            DOTween.To(GetterLerpValue, SetterLerpValue, 1.0f, GetDuration())
                .SetEase(Ease.OutExpo)
                .OnUpdate(OnLerpUpdate)
                .OnComplete(() => onFinishCalback?.Invoke())
                .SetAutoKill(true)
                .SetTarget(this);
        }

        /// <summary>
        /// 播放反向受击特效
        /// </summary>
        /// <param name="onFinishCalback">播放完毕后的回调</param>
        public virtual void PlayUnHitEffect(Action onFinishCalback)
        {
            SetterLerpValue(1.0f);
            SetEnableHitEffect(true);
            DOTween.To(GetterLerpValue, SetterLerpValue, 0.0f, GetDuration())
                .SetEase(Ease.InExpo)
                .OnUpdate(OnLerpUpdate)
                .OnComplete(() => onFinishCalback?.Invoke())
                .SetAutoKill(true)
                .SetTarget(this);
        }

        /// <summary>
        /// 缓动到目标效果
        /// </summary>
        /// <param name="targetValue">目标值【0~1】（0为正常值，1为反应值）</param>
        /// <param name="onFinishCallback">缓动完成后的回调</param>
        public virtual void DoTarget(float targetValue, Action onFinishCallback)
        {
            targetValue = Mathf.Clamp01(targetValue);
            if (GetEnableHitEffect() == false) SetEnableHitEffect(true);
            DOTween.To(GetterLerpValue, SetterLerpValue, targetValue, GetDuration())
                .SetEase(Ease.InOutExpo)
                .OnUpdate(OnLerpUpdate)
                .OnComplete(() => onFinishCallback?.Invoke())
                .SetAutoKill(true)
                .SetTarget(this);
        }

        public virtual bool GetEnableHitEffect() => m_enableHitEfect;

        public virtual void SetEnableHitEffect(bool enableHitEffect)
        {
            m_enableHitEfect = enableHitEffect;
            if (m_enableHitEfect)
            {
                SwitchMaterial2HitEffect();
            }
            else
            {
                SwitchMaterial2Default();
            }
        }

        public virtual float GetDuration() => m_duration;

        public virtual void SetHitEffecDuration(float newDuration)
        {
            m_duration = Mathf.Max(newDuration, 0.0f);
        }

        public virtual Color GetColor() => m_color;

        public virtual void SetColor(Color newColor)
        {
            m_color = newColor;
            RefreshHitEffectColor();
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

        protected void SwitchMaterial2HitEffect()
        {
            if (m_hitEffectMat == null)
            {
                Debug.LogWarning($"[{gameObject.name}] HitEffect material is null, cannot switch to hit effect mode.");
                return;
            }

            if (m_img != null)
            {
                m_img.material = m_hitEffectMat;
            }
            else if (m_spriteRender != null)
            {
                m_spriteRender.material = m_hitEffectMat;
            }
            else if (m_render != null)
            {
                m_render.material = m_hitEffectMat;
            }
        }

        protected void RefreshHitEffectColor()
        {
            if (m_hitEffectMat != null) m_hitEffectMat.SetColor(m_hitEffectColorID, GetColor());
        }

        protected void OnLerpUpdate()
        {
            if (m_hitEffectMat != null) m_hitEffectMat.SetFloat(m_hitEffectAmountID, GetterLerpValue());
        }

        protected float GetterLerpValue() => m_lerpAmount;
        protected void SetterLerpValue(float newValue) => m_lerpAmount = Mathf.Clamp01(newValue);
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

            m_hitEffectMat = new Material(shader);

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

            RefreshHitEffectColor();
        }

        protected void DisposeRes()
        {
            if (m_hitEffectMat != null)
            {
#if UNITY_EDITOR
                DestroyImmediate(m_hitEffectMat, true);
#else
                Destroy(m_hitEffectMat);
#endif
            }
            m_hitEffectMat = null;
        }
        #endregion
    }

}
