//using UnityEngine;

//namespace emotionBottle
//{
//    [RequireComponent(typeof(Collider2D))]
//    public class Hook : MonoBehaviour
//    {
//        // 碰撞到瓶子的回调事件
//        public event System.Action<Collider2D> OnBottleHit;
//        public event System.Action<Collider2D> OnFishHit;

//        // 防止重复触发碰撞
//        private bool hasHit = false;

//        private void Awake()
//        {
//            // 强制设置为触发器
//            Collider2D collider = GetComponent<Collider2D>();
//            collider.isTrigger = true;
//        }

//        private void OnTriggerEnter2D(Collider2D other)
//        {
//            if (hasHit) return;
//            if (other.CompareTag("bottle"))
//            {
//                hasHit = true;
//                OnBottleHit?.Invoke(other);
//            }
//            else if (other.CompareTag("fish"))
//            {
//                hasHit = true;
//                OnFishHit?.Invoke(other);
//            }


//        }

//        // 重置碰撞检测状态（比如钩子回到初始位置时）
//        public void ResetDetector()
//        {
//            hasHit = false;
//        }
//    }
//}
using UnityEngine;

namespace emotionBottle
{
    [RequireComponent(typeof(Collider2D))]
    public class Hook : MonoBehaviour
    {
        public event System.Action<Collider2D> OnBottleHit;
        public event System.Action<Collider2D> OnFishHit;

        private bool hasHit = false;

        private const string BOTTLE_TAG = "bottle";
        private const string FISH_TAG = "fish";

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            col.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasHit) return;

            if (other.CompareTag(BOTTLE_TAG))
            {
                hasHit = true;
                OnBottleHit?.Invoke(other);
            }
            else if (other.CompareTag(FISH_TAG))
            {
                hasHit = true;
                OnFishHit?.Invoke(other);
            }
        }

        public void ResetDetector()
        {
            hasHit = false;
        }
    }
}
