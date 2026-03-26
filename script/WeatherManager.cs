using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace emotionBottle
{
    [System.Serializable]
    public class weatherClass
    {
        public WeatherManager.weatherType weatherType;
        public GameObject weather;
        public Color32 ambientLightColor;
        public FragmentManager.emotionType emotionType;
        public AudioSource weatherAudio;
    }
    [System.Serializable]
    public class spicalWeatherUI
    {
        public WeatherManager.weatherType spicalWeatherType;
        public Sprite spicalSprite;
    }
    public class WeatherManager : MonoBehaviour
    {
        public enum weatherType
        {
            Sunny = 0,
            Rainy = 1,
            Cloudy = 2,
            Storm = 3,
            //-------------
            //�����������Ϳ������������ӣ����磺
            SuperCloudy = 4,  // ��������-calm
            Windy = 5,        // ����������-anticipation
            SuperSunny = 6,    // ��������-joy
            SuperRainy = 7,   // ������-��������-sadness
            Foggy = 8,        // ��-unease
            NightClear = 9,   // ��ҹ-loneliness
            Sleet = 10,       //���ѩ-hesitation
            Sandstorm = 11,     // ɳ����-fatigue
            Snow = 12,         // ѩ-Acceptance
            Dusk = 13,         // �ƻ�-meet


        }

        [SerializeField] public float changeTimeInSeconds = 30;
        [SerializeField] public float CooldownTime = 60;
        [SerializeField] public List<weatherClass> weatherList = new();
        [SerializeField] public List<spicalWeatherUI> weatherUIList = new();
        [SerializeField] private WeatherController weatherController;

        [SerializeField]public weatherType currentWeather;

        private Dictionary<weatherType, weatherClass> weatherCache;

        void Awake()
        {
            BuildCache();
        }

        void Start()
        {
            currentWeather = weatherType.Sunny;
            // weatherController.updateWeather(currentWeather);
            // EBGameManager.instance._fragmentManager.refreshFragment(currentWeather);
            StartCoroutine(delayStart());
        }
        private IEnumerator delayStart()
        {
            yield return new WaitForSeconds(14f);
            SetWeather(currentWeather);
        }

        void BuildCache()
        {
            weatherCache = new Dictionary<weatherType, weatherClass>();
            foreach (var w in weatherList)
            {
                if (!weatherCache.ContainsKey(w.weatherType))
                    weatherCache.Add(w.weatherType, w);
            }

        }

        public weatherClass GetWeather(weatherType type)
        {
            weatherCache.TryGetValue(type, out var result);
            return result;
        }
        public AudioSource GetAudio(weatherType type)
        {
            foreach (var weather in weatherList)
            {
                if (weather.weatherType == type)
                {
                    return weather.weatherAudio;
                }
            }
            return null;
        }

        public void SetWeather(weatherType type)
        {
            currentWeather = type;
            weatherController.updateWeather(type);
            EBGameManager.instance._fragmentManager.refreshFragment(type);
            EBGameManager.instance._seaController.changeAnimation(type.ToString());
            EBGameManager.instance._audioManager.changeAudio(GetAudio(type));
            if (EBGameManager.instance._deepSeaManager._isInSea)
            {
                EBGameManager.instance._deepSeaManager._deepSeaController.refreshFish();
            }
           
        }
        public Sprite GetSpicalWeatherSprite(weatherType type)
        {
            foreach(spicalWeatherUI weather in weatherUIList)
            {
                if (weather.spicalWeatherType == type)
                {
                    return weather.spicalSprite;
                }
            }
            return null;
        }
        public void changeSpicalWeather(weatherType type, float duration)
        {
            currentWeather=type;
            weatherController.PlayCenterTip(type,duration);
            weatherController.updateWeather(type);
            EBGameManager.instance._audioManager.changeAudio(GetAudio(type));
            if (EBGameManager.instance._deepSeaManager._isInSea)
            {
                EBGameManager.instance._deepSeaManager._deepSeaController.refreshFish();
            }
        }
    }
}
