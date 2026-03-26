using UnityEngine;
using UnityEngine.Rendering.Universal;
using DG.Tweening;

namespace emotionBottle
{
    public class Flicker : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] public Light2D light2D;

        [Header("Flicker Settings")]
        [SerializeField] private float flickerDuration = 0.1f;
        [SerializeField] private float flickerRange = 0.5f;

        [Header("Float Settings")]
        [SerializeField] private bool enableFloat = true;
        [SerializeField] private float floatRange = 0.5f;
        [SerializeField] private float floatDuration = 0.5f;
        [SerializeField] private float floatRangeJitter = 0.2f;
        [SerializeField] private float floatDurationJitter = 0.2f;
        [SerializeField] private float floatPhaseOffset = 0.3f;
        [SerializeField] private float floatStartDelayRange = 0.3f;

        [Header("Random Offset Settings")]
        [SerializeField] private float scaleRange = 0.3f;
        [SerializeField] private float outerRadiusRange = 0.3f;

        [Header("Fade Settings")]
        [SerializeField] private float fadeDuration = 0.5f;

        // ԭʼ״̬����
        private float originalIntensity;
        private float originalOuterRadius;
        private Vector3 originalPosition;
        private Vector3 originalScale;

        // Tweeners
        private Tweener intensityTween;
        private Tweener floatTween;
        private Tweener fadeTween;
        private bool initialized;

        #region Unity Lifecycle

        private void Awake()
        {
            if (light2D == null)
                light2D = GetComponent<Light2D>();

            if (light2D == null)
            {
                Debug.LogError("Flicker��δ�ҵ� Light2D ���");
                enabled = false;
                return;
            }
            initialized = false;
        }

        private void OnEnable()
        {
            if (initialized)
                StartFlicker();
        }

        private void OnDisable()
        {
            KillAllTweens();
            RestoreOriginalValues();
        }

        #endregion

        #region Initialization

        private void CacheOriginalValues()
        {
            originalIntensity = light2D.intensity;
            originalOuterRadius = light2D.pointLightOuterRadius;
            originalPosition = transform.position;
            originalScale = transform.localScale;
        }

        private void ApplyInitialRandomOffset()
        {
            // �ȱ��������
            float scale = Random.Range(
                originalScale.x - scaleRange,
                originalScale.x + scaleRange
            );
            transform.localScale = Vector3.one * scale;

            // ��뾶���
            light2D.pointLightOuterRadius = Random.Range(
                originalOuterRadius - outerRadiusRange,
                originalOuterRadius + outerRadiusRange
            );
        }

        public void InitializeAfterPlacement()
        {
            CacheOriginalValues();
            ApplyInitialRandomOffset();
            initialized = true;
            StartFlicker();
        }

        #endregion

        #region Flicker Logic

        public void StartFlicker()
        {
            KillAllTweens();

            StartIntensityFlicker();
            if (enableFloat)
                StartFloatMotion();
        }

        private void StartIntensityFlicker()
        {
            float min = Mathf.Max(0f, originalIntensity - flickerRange);
            float max = originalIntensity + flickerRange;

            intensityTween = DOTween.To(
                    () => light2D.intensity,
                    v => light2D.intensity = v,
                    max,
                    flickerDuration
                )
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true);
        }

        private void StartFloatMotion()
        {
            float range = Mathf.Max(0f, floatRange + Random.Range(-floatRangeJitter, floatRangeJitter));
            float duration = Mathf.Max(0.05f, floatDuration + Random.Range(-floatDurationJitter, floatDurationJitter));
            float startOffset = Random.Range(-floatPhaseOffset, floatPhaseOffset);
            float delay = Random.Range(0f, floatStartDelayRange);
            transform.position = new Vector3(
                originalPosition.x,
                originalPosition.y + startOffset,
                originalPosition.z
            );

            floatTween = DOTween.To(
                    () => transform.position.y,
                    y => transform.position = new Vector3(originalPosition.x, y, originalPosition.z),
                    originalPosition.y + range,
                    duration
                )
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetDelay(delay)
                .OnStepComplete(() =>
                {
                    if (floatTween == null) return;
                    float newRange = Mathf.Max(0f, floatRange + Random.Range(-floatRangeJitter, floatRangeJitter));
                    floatTween.ChangeEndValue(originalPosition.y + newRange, true);
                })
                .SetUpdate(true);
        }

        #endregion

        #region Fade In / Out����Ҫ���ص㣩

        /// <summary>
        /// ����޵��У�������
        /// </summary>
        public void FadeInLight()
        {
            KillFadeTween();

            light2D.intensity = 0f;

            fadeTween = DOTween.To(
                    () => light2D.intensity,
                    v => light2D.intensity = v,
                    originalIntensity,
                    fadeDuration
                )
                .SetEase(Ease.OutSine)
                .OnComplete(StartFlicker);
        }

        /// <summary>
        /// ����е��ޣ�����
        /// </summary>
        public void FadeOutLight()
        {
            KillFadeTween();
            KillAllTweens(); // ֹͣ��˸

            fadeTween = DOTween.To(
                    () => light2D.intensity,
                    v => light2D.intensity = v,
                    0f,
                    fadeDuration
                )
                .SetEase(Ease.InSine);
        }

        #endregion

        #region Utility

        public void KillAllTweens()
        {
            intensityTween?.Kill();
            floatTween?.Kill();
        }

        private void KillFadeTween()
        {
            fadeTween?.Kill();
        }

        private void RestoreOriginalValues()
        {
            if (!initialized) return;
            light2D.intensity = originalIntensity;
            light2D.pointLightOuterRadius = originalOuterRadius;
            transform.position = originalPosition;
            transform.localScale = originalScale;
        }
        public void stopFloat()
        {
            floatTween?.Kill();
        }
        #endregion
    }
}
