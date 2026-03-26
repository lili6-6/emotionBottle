
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace emotionBottle
{
    [System.Serializable]
    public class BestbottleSkin
    {
        public FragmentManager.emotionType emotionMask;
        public Sprite bottleSprite;
        public bool Match(FragmentManager.emotionType a, FragmentManager.emotionType b)
        {
            var combined = a | b;
            return combined == emotionMask;
        }
    }
    public class BottleManager : MonoBehaviour
    {
        public Sprite _defaultSkin => DefaultSkin;
        [SerializeField] private Sprite DefaultSkin;
        [SerializeField] private List<BestbottleSkin> bottleSkins = new();

        private Dictionary<FragmentManager.emotionType, Sprite> skinCache;
        private readonly List<BottleController> bottleList = new();
        private BottleController myBottle;
        public bool isBottling = false;

        void Awake()
        {
            BuildCache();
        }

        void BuildCache()
        {
            skinCache = new Dictionary<FragmentManager.emotionType, Sprite>();
            foreach (var skin in bottleSkins)
            {
                if (!skinCache.ContainsKey(skin.emotionMask))
                    skinCache.Add(skin.emotionMask, skin.bottleSprite);
            }
        }

        public void RegistController(BottleController controller)
        {
            if (!bottleList.Contains(controller))
                bottleList.Add(controller);
        }

        public void Bottling()
        {
            if (isBottling) return;
            myBottle = null;
            foreach (var controller in bottleList)
            {
                if (controller.gameObject.activeSelf && controller.isOtherBottle == false)
                {
                    myBottle = controller;
                    break;
                }
            }

            if (myBottle == null) return;

            myBottle.SyncSelectedFromUI();
            if (!myBottle.HasSelectedEmotions)
            {
                myBottle.ChangeAnimation(BottleController.state.Idle);
                return;
            }

            isBottling = true;
            myBottle.HideBottleForSend();
            //EBGameManager.instance._achievementManager.AddAcceptanceNum(1);
            myBottle.interactable.enabled = false;

            myBottle.ChangeAnimation(BottleController.state.Throwing);
            myBottle.SendMessage();
            StartCoroutine(throwAudioDelay());
            EBGameManager.instance._deepSeaManager._deepSeaController.changeButton.isInteractable = false;
            Debug.Log("�ӳ�ȥ");
            
        }
        private IEnumerator throwAudioDelay()
        {
            yield return new WaitForSeconds(1f);
            EBGameManager.instance._audioManager.ThrowBottleAudio.Play();
        }

        public Sprite GetBottleSprite(
            FragmentManager.emotionType a,
            FragmentManager.emotionType b)
        {
            var combined = a | b;
            return skinCache != null && skinCache.TryGetValue(combined, out var sprite)
                ? sprite
                : null;
        }
        public Sprite GetBottleSprite(FragmentManager.emotionType emotion)
        {
            return skinCache != null && skinCache.TryGetValue(emotion, out var sprite)
                ? sprite
                : null;
                
        }
    }
}
