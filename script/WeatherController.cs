
using DG.Tweening;
using Michsky.MUIP;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace emotionBottle
{
    public class WeatherController : MonoBehaviour
    {
        [SerializeField] private Ease rotateEase = Ease.Linear;
        [SerializeField] private float rotateDuration = 5f;
        [SerializeField] private WeatherManager weatherManager;
        [SerializeField] private Light2D globalLight;
        [SerializeField] private SpriteRenderer Atmosphere;
        [SerializeField] private CanvasGroup weatherGroup;
        [SerializeField] private RadialSlider changeSlider;
        [SerializeField] private RadialSlider coolDownSlider;
        [Header("weatherPanel")]
        [SerializeField] private RectTransform weather_UI;
        [Header("������ʾUI")]
        [SerializeField] private Image centerImage;

        private bool isSpicalWeather;
        private Tweener rotationTween;
        private Tweener lightTween;
        private Tweener atmosphereTween;

        private Coroutine sliderCoroutine;
        private Coroutine cooldownCoroutine;

        void Start()
        {
            StartCoroutine(delayStart());
        }
        public IEnumerator delayStart()
        {
            yield return new WaitForSeconds(14f);
            sliderCoroutine = StartCoroutine(RunSlider());
        }

        public void changeWeather()
        {
            if (isSpicalWeather) return;

            weatherGroup.interactable = false;
            weatherGroup.blocksRaycasts = false;

            if (cooldownCoroutine != null)
                StopCoroutine(cooldownCoroutine);

            cooldownCoroutine = StartCoroutine(RunCoolDown());

            autoChangeWeather();
        }

        private IEnumerator ChangeAnimation(WeatherManager.weatherType type)
        {
            if (rotationTween != null && rotationTween.IsActive())
                yield return rotationTween.WaitForCompletion();

            

            int targetIndex = (int)type;

            // �ٴΰ�ȫ�жϣ�˫���գ�
            if (targetIndex < 0 || targetIndex >= weather_UI.childCount)
                yield break;

            // ��¼������ԭʼ��ת
            List<RectTransform> childList = new List<RectTransform>();
            Dictionary<RectTransform, Vector3> childOriginalRot = new Dictionary<RectTransform, Vector3>();

            for (int i = 0; i < weather_UI.childCount; i++)
            {
                if (weather_UI.GetChild(i) is RectTransform child)
                {
                    childList.Add(child);
                    childOriginalRot.Add(child, child.localEulerAngles);
                }
            }

            float startLocalZ = weather_UI.localEulerAngles.z;
            if (startLocalZ < 0) startLocalZ += 360;

            int currentWeatherAngle = (int)weatherManager.currentWeather * 90;
            int targetWeatherAngle = targetIndex * 90;

            int angleDiff = targetWeatherAngle - currentWeatherAngle;
            int counterClockwiseDiff = angleDiff >= 0 ? 360 - angleDiff : Mathf.Abs(angleDiff);
            if (counterClockwiseDiff == 360) counterClockwiseDiff = 0;

            float totalRotateAmount = 360 * 5 + counterClockwiseDiff;

            float rotatedZ = 0f;

            rotationTween = DOTween.To(() => 0f, value =>
            {
                float delta = value - rotatedZ;
                rotatedZ = value;
                weather_UI.Rotate(0, 0, -delta);
            },
            totalRotateAmount,
            rotateDuration)
            .SetEase(rotateEase)
            .OnUpdate(() =>
            {
                float currentDelta = Mathf.DeltaAngle(startLocalZ, weather_UI.localEulerAngles.z);

                foreach (var child in childList)
                {
                    child.localRotation = Quaternion.Euler(
                        childOriginalRot[child] + new Vector3(0, 0, -currentDelta)
                    );
                }
            });

            yield return rotationTween.WaitForCompletion();

            weatherManager.SetWeather(type);
        }


        private void autoChangeWeather()
        {
            if (isSpicalWeather) return;

            WeatherManager.weatherType type =
                (WeatherManager.weatherType)Random.Range(0, 4);


            StartCoroutine(ChangeAnimation(type)); // ��֮ǰ©����
        }

        public void updateWeather(WeatherManager.weatherType type)
        {
            foreach (weatherClass weather in weatherManager.weatherList)
            {
                weather.weather.SetActive(false);

                if (weather.weatherType == type)
                {
                    weather.weather.SetActive(true);
                    setColor(weather);
                }
            }
        }
        private void setColor(weatherClass weather)
        {
            

            //��Χsprite
            Color startColor = Atmosphere.color;
            Color targetColor = weather.ambientLightColor;

            lightTween = DOTween.To(() =>0f, t =>
            {
                Color c=Color.Lerp(startColor, targetColor, t);
                globalLight.color = c;
            },
            1f,
            1f
            ).SetEase (Ease.InOutQuad);

            DOTween.To(
                () => 0f,
                t =>
                {
                    Color c = Color.Lerp(startColor, targetColor, t);
                   // c.a = startColor.a;   // ǿ������ alpha
                    Atmosphere.color = c;
                },
                1f,
                1f
            ).SetEase(Ease.InOutQuad);

            Color start = RenderSettings.ambientLight;
            Color end = weather.ambientLightColor;

            DOTween.To(
                () => start,
                x => RenderSettings.ambientLight = x,
                end,
                1f
            ).SetEase(Ease.InOutQuad);
        }


        public void PlayCenterTip(WeatherManager.weatherType type, float duration)
        {
            if (centerImage == null)
                return;

            isSpicalWeather = true;

            // ֹͣ�Զ�slider
            if (sliderCoroutine != null)
                StopCoroutine(sliderCoroutine);

            // ֹͣ��ȴ
            if (cooldownCoroutine != null)
                StopCoroutine(cooldownCoroutine);

            weatherGroup.interactable = false;
            weatherGroup.blocksRaycasts = false;

            centerImage.sprite = weatherManager.GetSpicalWeatherSprite(type);
            centerImage.gameObject.SetActive(true);

            RectTransform rect = centerImage.rectTransform;
            rect.localScale = Vector3.zero;
            rect.localRotation = Quaternion.identity;

            Sequence seq = DOTween.Sequence();

            Vector3 target=new Vector3(1.5f,1.5f,1.5f);
            seq.Append(rect.DOScale(target, 0.4f).SetEase(Ease.OutBack));
            seq.AppendInterval(duration);
            seq.Append(rect.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBack));

            seq.OnComplete(() =>
            {
                centerImage.gameObject.SetActive(false);

                isSpicalWeather = false;

                weatherGroup.interactable = true;
                weatherGroup.blocksRaycasts = true;

                sliderCoroutine = StartCoroutine(RunSlider());
            });
        }

        IEnumerator RunCoolDown()
        {
            float _elapsed = 0f;

            coolDownSlider.SliderValueRaw = coolDownSlider.maxValue;
            coolDownSlider.UpdateUI();

            while (_elapsed < weatherManager.CooldownTime)
            {
                if (isSpicalWeather) yield break;

                _elapsed += Time.deltaTime;
                float t = _elapsed / weatherManager.CooldownTime;

                coolDownSlider.SliderValueRaw =
                    Mathf.Lerp(coolDownSlider.maxValue,
                               coolDownSlider.minValue, t);

                coolDownSlider.UpdateUI();
                yield return null;
            }

            weatherGroup.interactable = true;
            weatherGroup.blocksRaycasts = true;
        }

        IEnumerator RunSlider()
        {
            while (true)
            {
                if (isSpicalWeather)
                {
                    yield return null;
                    continue;
                }

                float elapsed = 0f;

                changeSlider.SliderValueRaw = changeSlider.minValue;
                changeSlider.UpdateUI();

                while (elapsed < weatherManager.changeTimeInSeconds)
                {
                    if (isSpicalWeather) yield break;

                    elapsed += Time.deltaTime;
                    float t = elapsed / weatherManager.changeTimeInSeconds;

                    changeSlider.SliderValueRaw =
                        Mathf.Lerp(changeSlider.minValue,
                                   changeSlider.maxValue, t);

                    changeSlider.UpdateUI();
                    yield return null;
                }

                changeSlider.SliderValueRaw = changeSlider.maxValue;
                changeSlider.UpdateUI();

                autoChangeWeather();
            }
        }

        public void resetSlider(RadialSlider slider)
        {
            slider.SliderValueRaw = slider.minValue;
            slider.UpdateUI();
        }
    }
}

