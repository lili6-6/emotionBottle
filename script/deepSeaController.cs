
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.Cinemachine;
using Michsky.MUIP;

namespace emotionBottle
{
    public class deepSeaController : MonoBehaviour
    {
        [SerializeField] public ButtonManager changeButton;
        [SerializeField] private Transform bottleHolder;
        [SerializeField] private GameObject bottlePrefab;
        [SerializeField] private GameObject fragment_UIPrefab;
        [SerializeField] private int bottleCount;
        [SerializeField] private Transform fishHolder;
        [SerializeField] private int fishCount;
        [SerializeField] private Animator UIAnimator;
        [SerializeField] private int maxFishCount = 10;
        [SerializeField] private int maxBottleCount = 5;
        [SerializeField] private float rotation;
        [Header("������������")]
        //
        [SerializeField] public CinemachineCamera deepSeaCamera;

        private FragmentManager fragmentManager;

        // �����Χ����
        private readonly Vector2 spawnRangeX = new Vector2(-16f, 16f);
        private readonly Vector2 spawnRangeY = new Vector2(-7f, 7f);
        private const float spawnZ = 0f;

        private Vector2 fishSpawnX=new Vector2(-18f, 18f);
        private Vector2 fishSpawnY=new Vector2(-9f, 9f);

        
        void Start()
        {
            fragmentManager = EBGameManager.instance._fragmentManager;
            //refreshBottle();
            //refreshFish();
            
        }

        //ˢ��ƿ���б�
        public void refreshBottle()
        {
            List<bottle> sourceList = EBGameManager.instance._deepSeaManager.bottleList;
            if (sourceList == null || sourceList.Count == 0) return;

            int capacity = Mathf.Min(bottleCount, maxBottleCount - bottleHolder.childCount);
            if (capacity <= 0) return;

            HashSet<Sprite> usedSkins = new HashSet<Sprite>();
            for (int i = 0; i < bottleHolder.childCount; i++)
            {
                var controller = bottleHolder.GetChild(i).GetComponent<BottleController>();
                if (controller != null && controller.bottle != null && controller.bottle.sprite != null)
                {
                    usedSkins.Add(controller.bottle.sprite);
                }
            }

            List<bottle> candidates = new List<bottle>(sourceList);
            for (int i = candidates.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
            }

            int spawned = 0;
            foreach (var item in candidates)
            {
                if (spawned >= capacity) break;
                if (item == null || item.bottleSkin == null) continue;
                if (usedSkins.Contains(item.bottleSkin)) continue;

                CreateBottle(item);
                usedSkins.Add(item.bottleSkin);
                spawned++;
            }
        }

        //����ƿ��
        private void CreateBottle(bottle target)
        {
            float randomX = Random.Range(spawnRangeX.x, spawnRangeX.y);
            float randomY = Random.Range(spawnRangeY.x, spawnRangeY.y);
            int layer = Random.Range(22, 31);

            if (bottleHolder.childCount >= maxBottleCount)
            {
                return;
            }
            GameObject newbottle = Instantiate(bottlePrefab, bottleHolder);
            BottleController targetBottle = newbottle.GetComponent<BottleController>();

            newbottle.transform.localPosition = new Vector3(randomX, randomY, spawnZ);
            newbottle.transform.rotation=new Quaternion(0,0,Random.Range(-rotation,rotation),1);

            targetBottle.otherStory.text = target.text;
            targetBottle.bottle.sprite = target.bottleSkin;
            targetBottle.bottle.sortingOrder=layer;
            targetBottle.bottle_UI.sprite = target.bottleSkin;
            Debug.Log(targetBottle.bottle_UI.sprite);

            List<FragmentManager.emotionType> targetEmotionList =
                FragmentManager.GetSelectedEmotions(target.emotionType);

            SetupFragments(targetBottle, targetEmotionList);
        }

        //������Ƭ�ƹ�
        public void SetupFragments(
            BottleController bottle,
            List<FragmentManager.emotionType> emotionList)
        {
            if (emotionList == null || emotionList.Count == 0) return;

            Color32 a = fragmentManager.GetColor(emotionList[0]);
            bottle.setLightColor(a);

            CreateFragmentUI(bottle, emotionList[0]);

            if (emotionList.Count < 2) return;

            Color32 b = fragmentManager.GetColor(emotionList[1]);
            bottle.setLightColor(a, b);

            GameObject fragmentB = CreateFragmentUI(bottle, emotionList[1]);
            fragmentB.GetComponent<RectTransform>().anchoredPosition =
                new Vector2(-200, 0);
        }
        //����ui��Ƭ
        private GameObject CreateFragmentUI(BottleController targetBottle,FragmentManager.emotionType emotion)
        {
            targetBottle.carryFragments.Add(emotion);
            GameObject go = Instantiate(fragment_UIPrefab, targetBottle.fragmentHolder);
            go.GetComponent<RectTransform>().localScale= new Vector3(2.5f, 2.5f, 2.5f);
            go.GetComponent<Fragment>().image.sprite =
                fragmentManager.GetSprite(emotion);
            return go;
        }

        public void refreshFish()
        {
            float randomX, randomY;

            for (int i = 0; i < fishCount; i++)
            {
               
                int j = Random.Range(-1, 1);
               
                 randomY = Random.Range(fishSpawnY.x, fishSpawnY.y-5f);
                int index=Random.Range(0, EBGameManager.instance._deepSeaManager.fisheList.Count);
                if(fishHolder.childCount>maxFishCount)
                {
                    break;
                }
                GameObject newfish = Instantiate(EBGameManager.instance._deepSeaManager.fisheList[index], fishHolder);
                float randomScale = Random.Range(0.8f, 1.1f);
                float originScale=newfish.transform.localScale.x;
                newfish.transform.localScale = new Vector3(randomScale* originScale, randomScale* originScale, randomScale * originScale);

                if (j >= 0)
                {
                    randomX =Random.Range(fishSpawnX.y,fishSpawnX.y+5f);
                }
                else
                {
                    randomX =Random.Range(fishSpawnX.x-5f,fishSpawnX.x);
                }
                newfish.GetComponent<fishController>().setCamera(deepSeaCamera);
                newfish.GetComponent<fishController>().setDeepSeaController(this);
                newfish.transform.localPosition = new Vector3(randomX, randomY, spawnZ);
               // Debug.Log(newfish.transform.position);
            }
        }
        public void changeAnimation(string target)
        {
            UIAnimator.SetBool("Fish",false);
            UIAnimator.SetBool("Conch", false);

            UIAnimator.SetBool(target, true);
        }
    }
}
