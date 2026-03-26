using DG.Tweening;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
using System.Collections.Generic;

namespace emotionBottle
{


    public class AchievementController : MonoBehaviour
    {
        [SerializeField] private AchievementManager achievementManager;
        [SerializeField] private achievementUI_EXT achievementUI;
        [Header("��������")]
        [SerializeField] private float duration = 0.5f;
        [SerializeField] private Ease aniEase = Ease.OutBack;
        [Header("��ȡ��Ʒ")]
        //[SerializeField] private Image bgPanel;
        [SerializeField] private RectTransform textHolder;
        [SerializeField] private TextMeshProUGUI describeText;

        private List<FragmentManager.emotionType> obtainEmotionTypeList = new List<FragmentManager.emotionType>();

        private CanvasGroup canvas;
        private Tweener showAchieve;
        private Tweener hideAchievement;
        void Start()
        {
            canvas = achievementUI.GetComponent<CanvasGroup>();
        }

        // Update is called once per frame
        void Update()
        {

        }
        public void showAchievement()
        {
            RectTransform rect = achievementUI.GetComponent<RectTransform>();

            Sequence seq = DOTween.Sequence();

            // �ƶ������ (-300, 220, 0)
            seq.Append(rect.DOAnchorPos3D(new Vector3(-150f, 220f, 0f), duration).SetEase(aniEase));
            seq.Join(canvas.DOFade(1f, duration).SetEase(aniEase));

            seq.AppendInterval(7f);

            // �ص�ԭʼλ�� (0, 220, 0)
            seq.Append(rect.DOAnchorPos3D(new Vector3(150f, 220f, 0f), duration).SetEase(aniEase));
            seq.Join(canvas.DOFade(0f, duration).SetEase(aniEase));

            seq.OnComplete(() =>
            {
                Debug.Log("�ɾͶ������, anchoredPosition: " + rect.anchoredPosition);
            });
        }

        public void setAchievement(int id)
        {
            Debug.Log("���Դ�ɳɾ�ID: " + id);
            foreach (achievementClass achievement in achievementManager.achievementList)
            {
                if (achievement.achievementID == id)
                {
                    achievementUI.Name.text = achievement.achievementName;
                    achievementUI.Icon.sprite = achievement.achievementIcon;
                    achievementUI.Description.text = achievement.achievementDescription;
                    Debug.Log("�ɾʹ��: " + achievement.achievementName);
                    showAchievement();
                    EBGameManager.instance._deepSeaManager.ExitSea();
                    EBGameManager.instance._audioManager.achievementAudio?.Play();
                    setScene(id);
                    achievement.isAchieved = true;
                    break;
                }
            }
        }
        public void setScene(int id)
        {
            switch (id)
            {
                case 1:
                    //calm�ɾʹ�ɣ�
                    EBGameManager.instance._weatherManager.changeSpicalWeather(WeatherManager.weatherType.SuperCloudy,30f);
                    break;
                case 2:
                    //anticipation�ɾʹ�ɣ�
                    EBGameManager.instance._weatherManager.changeSpicalWeather(WeatherManager.weatherType.Windy, 30f);
                    break;
                case 3:
                    //joy�ɾʹ�ɣ�
                    EBGameManager.instance._weatherManager.changeSpicalWeather(WeatherManager.weatherType.SuperSunny, 30f);
                    break;
                case 4:
                    //sadness�ɾʹ�ɣ�
                    EBGameManager.instance._weatherManager.changeSpicalWeather(WeatherManager.weatherType.SuperRainy, 30f);
                    break;
                case 5:
                    //unease�ɾʹ�ɣ�
                    EBGameManager.instance._weatherManager.changeSpicalWeather(WeatherManager.weatherType.Foggy, 30f);
                    break;
                case 6:
                    //loneliness�ɾʹ�ɣ�
                    EBGameManager.instance._weatherManager.changeSpicalWeather(WeatherManager.weatherType.NightClear, 30f);
                    break;
                case 7:
                    //hesitation�ɾʹ�ɣ�
                    EBGameManager.instance._weatherManager.changeSpicalWeather(WeatherManager.weatherType.Windy, 30f);
                    break;
                case 8:
                    //fatigue�ɾʹ�ɣ�
                    EBGameManager.instance._weatherManager.changeSpicalWeather(WeatherManager.weatherType.Sandstorm, 30f);
                    break;
                case 9:
                    //meet�ɾʹ�ɣ�
                    EBGameManager.instance._weatherManager.changeSpicalWeather(WeatherManager.weatherType.Dusk, 30f);
                    break;
                case 10:
                    //acceptance�ɾʹ�ɣ�
                    EBGameManager.instance._weatherManager.changeSpicalWeather(WeatherManager.weatherType.Snow, 30f);
                    break;
                case 11:
                    //fish�ɾʹ�ɣ�
                    EBGameManager.instance._seaController.changeAnimation("Fish");
                    
                    //EBGameManager.instance._weatherManager.changeSpicalWeather(WeatherManager.weatherType.Fish, 45f);
                    break;
                default:
                    break;
            }
        }

        public void GetST(GameObject target)
        {
            
            GameObject newText = Instantiate(describeText.gameObject, textHolder);
            newText.GetComponent<TextMeshProUGUI>().text = target.GetComponent<Obtain>().itemDescribe;
            Vector3 originPosition= newText.gameObject.GetComponent<RectTransform>().position;
            
            DOTween.To(()=> newText.gameObject.GetComponent<RectTransform>().position,
                x=> newText.gameObject.GetComponent<RectTransform>().position=x,
                new Vector3(newText.gameObject.GetComponent<RectTransform>().position.x, newText.gameObject.GetComponent<RectTransform>().position.y+10, newText.gameObject.GetComponent<RectTransform>().position.z),
                2f)
                .SetEase(Ease.InOutBack)
                .OnComplete(()=>
                {
                    GameObject.Destroy(newText.gameObject);
                    newText.gameObject.GetComponent<RectTransform>().position = originPosition;
                });

        }
    }
}
