//using NUnit.Framework;
//using UnityEngine;
//using System.Collections.Generic;

//namespace emotionBottle
//{
//    [System.Serializable]
//    public class fragmentClass
//    {
//        public FragmentManager.emotionType type;
//        public Sprite sprite;
//        public Color32 lightColor;
//    }

//    public class FragmentManager : MonoBehaviour
//    {
//        [System.Flags]
//        public enum emotionType
//        {
//            none=0,
//            Calm=1<<0,       // 平静、安定
//            Anticipation=1<<1, // 期待、预感到将要发生什么
//            Joy=1<<2,         // 喜悦、轻微的快乐
//            Sadness=1<<3,    // 难过、低落
//            Unease=1<<4,     // 不安、隐约的焦虑
//            Loneliness=1<<5,  // 孤独、被隔离的感觉
//            Hesitation=1<<6, // 犹豫、迟疑不决
//            Fatigue=1<<7,    // 疲惫、精神或情绪耗尽


//        }
//        public FragmentController _fragmentController => fragmentController;
//        [SerializeField] private FragmentController fragmentController;

//        [SerializeField]public List<fragmentClass> emotionList=new List<fragmentClass>();

//        private void Awake()
//        {

//        }
//        void Start()
//        {

//        }

//        // Update is called once per frame
//        void Update()
//        {

//        }
//        public void refreshFragment(WeatherManager.weatherType weatherType)
//        {
//            _fragmentController.refreshFragment(weatherType);
//        }

//        /// <summary>
//        /// 根据 emotionType 获取对应的情绪颜色
//        /// </summary>
//        public Color32 GetColor(FragmentManager.emotionType type)
//        {
//            foreach (fragmentClass fragment in EBGameManager.instance._fragmentManager.emotionList)
//            {
//                if (fragment.type == type)
//                    return fragment.lightColor;
//            }

//            return new Color32(255, 255, 255, 255);
//        }
//        public Sprite GetSprite(FragmentManager.emotionType type)
//        {
//            foreach (fragmentClass fragment in EBGameManager.instance._fragmentManager.emotionList)
//            {
//                if (fragment.type == type)
//                    return fragment.sprite;
//            }
//            return null;
//        }
//        public static int GetSelectedCount(FragmentManager.emotionType value)
//        {
//            int count = 0;

//            foreach (FragmentManager.emotionType e in
//                     System.Enum.GetValues(typeof(FragmentManager.emotionType)))
//            {
//                if (e == FragmentManager.emotionType.none) continue;

//                if (value.HasFlag(e))
//                    count++;
//            }

//            return count;
//        }

//        public static List<FragmentManager.emotionType> GetSelectedEmotions(
//    FragmentManager.emotionType value)
//        {
//            List<FragmentManager.emotionType> result = new();

//            foreach (FragmentManager.emotionType e in
//                     System.Enum.GetValues(typeof(FragmentManager.emotionType)))
//            {
//                if (e == FragmentManager.emotionType.none) continue;

//                if (value.HasFlag(e))
//                    result.Add(e);
//            }

//            return result;
//        }

//    }
//}
using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

namespace emotionBottle
{
    [System.Serializable]
    public class fragmentClass
    {
        public FragmentManager.emotionType type;
        public Sprite sprite;
        public Color32 lightColor;
    }

    public class FragmentManager : MonoBehaviour
    {
        [System.Flags]
        public enum emotionType
        {
            none = 0,
            Calm = 1 << 0,       // 平静、安定
            Anticipation = 1 << 1, // 期待、预感到将要发生什么
            Joy = 1 << 2,         // 喜悦、轻微的快乐
            Sadness = 1 << 3,    // 难过、低落
            Unease = 1 << 4,     // 不安、隐约的焦虑
            Loneliness = 1 << 5,  // 孤独、被隔离的感觉
            Hesitation = 1 << 6, // 犹豫、迟疑不决
            Fatigue = 1 << 7,    // 疲惫、精神或情绪耗尽
            //特殊情绪碎片
            Meet=1 << 8,//遇见、留言碎片
            Acceptance =1<< 9,//接受、回信碎片
            Fishing=1 << 10, //钓鱼碎片

            spical=Meet | Acceptance | Fishing //特殊碎片的组合，方便判断


        }
        public FragmentController _fragmentController => fragmentController;
        [SerializeField] private FragmentController fragmentController;

        [SerializeField] public List<fragmentClass> emotionList = new List<fragmentClass>();

        private Dictionary<emotionType, fragmentClass> emotionCache;

        private void Awake()
        {
            BuildCache();
        }

        private void BuildCache()
        {
            emotionCache = new Dictionary<emotionType, fragmentClass>();
            foreach (var fragment in emotionList)
            {
                if (!emotionCache.ContainsKey(fragment.type))
                    emotionCache.Add(fragment.type, fragment);
            }
        }

        public void refreshFragment(WeatherManager.weatherType weatherType)
        {
            _fragmentController.refreshFragment(weatherType);
        }

        //获取对应颜色
        public Color32 GetColor(emotionType type)
        {
            return emotionCache != null && emotionCache.TryGetValue(type, out var data)
                ? data.lightColor
                : new Color32(255, 255, 255, 255);
        }

        //获取对应sprite
        public Sprite GetSprite(emotionType type)
        {
            return emotionCache != null && emotionCache.TryGetValue(type, out var data)
                ? data.sprite
                : null;
        }

        //获取选中数量
        public static int GetSelectedCount(emotionType value)
        {
            int count = 0;
            foreach (emotionType e in System.Enum.GetValues(typeof(emotionType)))
            {
                if (e != emotionType.none && value.HasFlag(e))
                    count++;
            }
            return count;
        }

        //获取选中碎片
        public static List<emotionType> GetSelectedEmotions(emotionType value)
        {
            List<emotionType> result = new();
            foreach (emotionType e in System.Enum.GetValues(typeof(emotionType)))
            {
                if (e != emotionType.none && value.HasFlag(e))
                    result.Add(e);
            }
            return result;
        }

        //获取列表中的碎片数量
        public int GetEmotionsCount(emotionType value)
        {
            int count = 0;
            for(int i = 0;i<fragmentController._fragmentUIList.transform.childCount ;i++)
            {
                if(fragmentController._fragmentUIList.transform.GetChild(i).GetComponent<Fragment>()._type == value)
                {
                    count++;
                }
            }
            return count;
        }
    }
}