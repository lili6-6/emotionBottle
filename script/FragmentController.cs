using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

namespace emotionBottle
{
    public class FragmentController : MonoBehaviour
    {
        private const int MaxFragmentCount = 20;
        public float _fadeDuration => fadeDuration;
        public List<Fragment> _fragments => fragmentList;
        public RectTransform _fragmentUIList => FragmentUIList;

        [SerializeField] private RectTransform FragmentUIList;
        [SerializeField] private GameObject FragmentPrefab;
        [SerializeField] private GameObject FragmentPrefab_UI;
        [SerializeField] private float fadeDuration;

        private List<Fragment> fragmentList = new();

        [Header("碎片飞出动画参数")]
        [SerializeField] private float animTime =1f; // 动画时长，灵动不拖沓
        [SerializeField] private float upMove = 2f;     // 向上飘的距离
        [SerializeField] private float randomX = 5f;    // X轴随机偏移（左右飘，核心灵动点）
        [SerializeField] private float endScale = 0.05f; // 最终缩小比例
        //按照天气类型刷新碎片
        public void refreshFragment(WeatherManager.weatherType type)
        {
            int currentCount = GetSceneFragmentCountUnderSelf();
            if (currentCount >= MaxFragmentCount)
            {
                Debug.Log($"碎片数量已达上限({MaxFragmentCount})，本次天气切换不刷新碎片。");
                return;
            }

            Debug.Log("刷新碎片");
            weatherClass currentWeather = EBGameManager.instance._weatherManager.weatherList
                .Find(w => w.weatherType == type);

            if (currentWeather == null) return;

            List<FragmentManager.emotionType> emotions = FragmentManager.GetSelectedEmotions(currentWeather.emotionType);
            int canSpawnCount = Mathf.Min(emotions.Count, MaxFragmentCount - currentCount);
            for (int i=0;i< canSpawnCount;i++)
            {
                int index = Random.Range(0, emotions.Count);
                spawFragment(emotions[index]); 
            }
            //foreach (var emotion in FragmentManager.GetSelectedEmotions(currentWeather.emotionType))
            //{
            //    spawFragment(emotion);
            //}
        }

        private int GetSceneFragmentCountUnderSelf()
        {
            int count = 0;
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                if (child != null && child.GetComponent<Fragment>() != null)
                {
                    count++;
                }
            }
            return count;
        }
        //生成碎片
        public void spawFragment(FragmentManager.emotionType emotion)
        {
            GameObject go = Instantiate(FragmentPrefab, transform);
            Fragment fragment = go.GetComponent<Fragment>();

            float x = Random.Range(-16f, 16f);
            float y = Random.Range(-7f, 0f);
            go.transform.localPosition = new Vector3(x, y, 0f);

            fragment.type = emotion;
            fragment.RegistController(this);

            fragment.sprite.sprite =
                EBGameManager.instance._fragmentManager.GetSprite(emotion);

            fragment.GetComponent<Flicker>().light2D.color =
                EBGameManager.instance._fragmentManager.GetColor(emotion);

            fragment.GetComponent<Flicker>().InitializeAfterPlacement();
            fragment.fadeIn();
        }

        //将碎片添加到UI列表
        public void addToList(FragmentManager.emotionType type)
        {
            GameObject go = Instantiate(FragmentPrefab_UI, FragmentUIList);
            Fragment fragment = go.GetComponent<Fragment>();
            go.GetComponent<RectTransform>().localEulerAngles = new Vector3(0f, 0f, -90f);

            fragment.type = type;
            fragment.RegistController(this);
            fragment.image.sprite =
                EBGameManager.instance._fragmentManager.GetSprite(type);

            fragment.GetComponent<Flicker>().light2D.color =
                EBGameManager.instance._fragmentManager.GetColor(type);

            fragment.GetComponent<Flicker>().InitializeAfterPlacement();
            fragment.fadeIn_UI();
            fragmentList.Add(fragment);
            Debug.Log("add fragment to list: " + type.ToString());

            EBGameManager.instance._achievementManager.AddFragmentNum(type);

            
        }
        //从UI列表中移除碎片
        public void removeToList(FragmentManager.emotionType type)
        {
            float upTime = animTime * 0.55f;
            float downTime = animTime * 0.45f;

            float upHeight = upMove;
            float downHeight = upMove;

            float sideOffset = Random.Range(-randomX, randomX);

            for (int i = fragmentList.Count - 1; i >= 0; i--)
            {
                if (fragmentList[i]._type == type)
                {
                    RectTransform fragmentTrans = fragmentList[i]
    .GetComponent<RectTransform>()
    .GetChild(0) as RectTransform;

                    if (fragmentTrans == null) return;

                    // Kill old tweens
                    fragmentTrans.DOKill();

                    Fragment fragment = fragmentList[i].GetComponent<Fragment>();
                    CanvasGroup cg = fragment.canvasGroup;
                    cg.DOKill();
                    cg.alpha = 1f;

                    // 起始位置
                    Vector3 startPos = fragmentTrans.position;

                    // 顶点（向上）
                    Vector3 peakPos = startPos + new Vector3(
                        sideOffset * 0.4f,
                        upHeight,
                        0
                    );

                    // 落点（比起点略低，制造“掉下去”的感觉）
                    Vector3 endPos = startPos + new Vector3(
                        sideOffset,
                        -downHeight,
                        0
                    );

                    // ================= 动画序列 =================
                    Sequence seq = DOTween.Sequence();

                    // 0️⃣ 极轻的“被拽一下”
                    seq.Append(fragmentTrans
                        .DOPunchScale(Vector3.one * 0.06f, 0.12f, 4, 0.6f)
                        .SetEase(Ease.OutQuad));

                    // 1️⃣ 上升段（快起慢停）
                    seq.Append(fragmentTrans.DOMove(peakPos, upTime)
                        .SetEase(Ease.OutCubic));

                    // 2️⃣ 下坠段（慢起快落 = 重力）
                    seq.Append(fragmentTrans.DOMove(endPos, downTime)
                        .SetEase(Ease.InQuad));

                    // 3️⃣ 下坠过程中同步变化
                    seq.Join(fragmentTrans.DOScale(endScale, downTime)
                        .SetEase(Ease.InBack));

                    seq.Join(cg.DOFade(0f, downTime)
                        .SetEase(Ease.InSine));

                    // 4️⃣ 结束
                    seq.OnComplete(() =>
                    {
                        Destroy(fragmentList[i].gameObject);
                        fragmentList.RemoveAt(i);
                    });

                    break;


                }
            }
        }
    }
}
