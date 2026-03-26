using DG.Tweening;
using Michsky.MUIP;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace emotionBottle
{
    public class BottleController : Obtain
    {
        public enum state
        {
            Idle,
            Throwing,
            Returning
        }
        [SerializeField] public Collider2D interactable;
        [Header("UI & Render")]
        [SerializeField] private CanvasGroup canvas;
        [SerializeField] private Animator animator;
        [SerializeField] private DropdownMultiSelect dropdown;
        [SerializeField] public SpriteRenderer bottle;
        [SerializeField] public Image bottle_UI;

        [SerializeField] private TMP_InputField myStoryInput;
        [SerializeField] private TextMeshProUGUI otherComments;
        [SerializeField] public Transform lightHolder;
        [SerializeField] public RectTransform lightHolder_UI;
        [SerializeField] public RectTransform fragmentHolder;
        [SerializeField] private ButtonManager throwButton;
        [Header("otherBottle")]
        [SerializeField] public TextMeshProUGUI otherStory;
        [SerializeField] private TMP_InputField myComments;
        [SerializeField] private ButtonManager button;

        [Header("瓶子参数")]
        [Range(0.2f, 2f)]
        [SerializeField] public float weight = 1f;
        [SerializeField] public bool isOtherBottle = true;

        [SerializeField] private AIChatManager chatManager;

        private Sprite initSkin;
        private readonly List<string> selectedType = new();
        public List<FragmentManager.emotionType> carryFragments = new List<FragmentManager.emotionType>();
        private readonly List<string> availableEmotionList = new();

        private state currentState = state.Idle;
        public bool HasSelectedEmotions => selectedType.Count > 0;
        public void SyncSelectedFromUI() => RefreshSelectedList();

        void Start()
        {
            item = bottle_UI.gameObject;
            itemDescribe = "一个" + bottle.sprite.name + "瓶子";
            EBGameManager.instance._bottleManager.RegistController(this);
            if (isOtherBottle) return;
            initSkin = EBGameManager.instance._bottleManager._defaultSkin;
            bottle.sprite = initSkin;
            bottle_UI.sprite = initSkin;
        }

        /// 下拉项切换回调：限制最多选择 2 个 emotion，并刷新瓶子表现
        private void OnItemToggled(int index, bool isOn)
        {
            if (isOn && GetCurrentSelectedCount() > 2)
            {
                ForceToggleOff(index);
                return;
            }

            StopAllCoroutines();
            StartCoroutine(RefreshBottleNextFrame());
        }
        /// 获取当前被选中的 emotion 数量
        private int GetCurrentSelectedCount()
        {
            int count = 0;
            foreach (var item in dropdown.items)
                if (item.isOn) count++;
            return count;
        }
        // 强制关闭指定 index 的 toggle（用于超过 2 个选择时回退）
        private void ForceToggleOff(int index)
        {
            Toggle toggle = dropdown.itemParent
                .GetChild(index)
                .GetComponent<Toggle>();

            toggle.isOn = false;
            dropdown.items[index].isOn = false;
        }
        // 刷新瓶子表现的协程：等待 UI 状态更新后同步 selectedType 并改变瓶子外观
        private IEnumerator RefreshBottleNextFrame()
        {
            yield return null;
            RefreshSelectedList();
            ChangeBottle();
        }
        // 同步 selectedType 与下拉框当前状态
        private void RefreshSelectedList()
        {
            selectedType.Clear();
            foreach (var item in dropdown.items)
                if (item.isOn)
                    selectedType.Add(item.itemName);
        }
        // 根据当前选择数量刷新瓶子表现：0 → 重置，1 → 单情绪，2 → 双情绪
        private void ChangeBottle()
        {
            switch (selectedType.Count)
            {
                case 0:
                    ResetBottle();
                    break;
                case 1:
                    ApplySingleEmotion(selectedType[0]);
                    break;
                case 2:
                    ApplyDoubleEmotion(selectedType[0], selectedType[1]);
                    break;
            }
        }
        // 0 情绪：重置为初始状态
        private void ResetBottle()
        {
            bottle.sprite = initSkin;
            bottle_UI.sprite = initSkin;
            bottle.color = Color.white;
            bottle_UI.color = Color.white;
        }
        // 单情绪：改变瓶子颜色
        private void ApplySingleEmotion(string value)
        {
            if (!TryParseEmotion(value, out var emotion)) return;
            Sprite best= EBGameManager.instance._bottleManager.GetBottleSprite(emotion);
            if(best!=null)
            {
                bottle.sprite = best;
                bottle_UI.sprite = best;
                bottle.color = Color.white;
                bottle_UI.color = Color.white;
                setLightColor(EBGameManager.instance._fragmentManager.GetColor(emotion));
                return;
            }
            else
            {
                Color32 c = EBGameManager.instance._fragmentManager.GetColor(emotion);
            bottle.sprite = EBGameManager.instance._bottleManager._defaultSkin;
            bottle_UI.sprite = bottle.sprite;

            bottle.color = c;
            bottle_UI.color = c;
            setLightColor(c);
            }

            
        }
        // 双情绪：优先最佳皮肤，否则颜色叠加
        private void ApplyDoubleEmotion(string a, string b)
        {
            if (!TryParseEmotion(a, out var e1) ||
                !TryParseEmotion(b, out var e2))
                return;

            Sprite best =
                EBGameManager.instance._bottleManager.GetBottleSprite(e1, e2);
            Color c1 = EBGameManager.instance._fragmentManager.GetColor(e1);
            Color c2 = EBGameManager.instance._fragmentManager.GetColor(e2);

            Sprite best1= EBGameManager.instance._bottleManager.GetBottleSprite(e1);
            Sprite best2= EBGameManager.instance._bottleManager.GetBottleSprite(e2);
            if(best1!=null||best2!=null)
             {
                if (best1 != null && best2 != null) return;
                best = best1 != null ? best1 : best2;
                bottle.sprite = best;
                bottle_UI.sprite = best;
                bottle.color = Color.white;
                bottle_UI.color = Color.white;
             }
            
            else if (best != null)
            {
                bottle.sprite = best;
                bottle_UI.sprite = best;
                bottle.color = Color.white;
                bottle_UI.color = Color.white;
                setLightColor(c1, c2);
            }
            else
            {
                


                Color blended = BlendColorHSV(c1, c2);

                ChangeBottleColorSmooth(blended);
                setLightColor(c1, c2);
            }
        }
        /// 安全地将 string 转换为 emotionType
        private bool TryParseEmotion(string value, out FragmentManager.emotionType emotion)
        {
            return Enum.TryParse(value, out emotion);
        }
        // 显示瓶子 UI，并初始化下拉监听
        public void ShowBottle()
        {
            canvas.alpha = 1;
            canvas.interactable = true;
            canvas.blocksRaycasts = true;
            EBGameManager.instance._audioManager.OpenBottleAudio.Play();

            StartCoroutine(InitDropdown());
        }
        IEnumerator InitDropdown()
        {
            UpdateDrop();

            yield return null;

            ApplySavedSelections(new HashSet<string>(availableEmotionList));
            BindDropdownListeners();
        }
        // 根据当前碎片刷新下拉列表
        private void BindDropdownListeners()
        {
            for (int i = 0; i < dropdown.items.Count; i++)
            {
                int index = i;
                dropdown.items[i].onValueChanged.RemoveAllListeners();
                dropdown.items[i].onValueChanged.AddListener(
                    isOn => OnItemToggled(index, isOn)
                );
            }
        }
        /// 根据当前碎片刷新下拉列表
        private void UpdateDrop()
        {
            dropdown.items.Clear();

            foreach (Transform child in dropdown.itemParent)
                Destroy(child.gameObject);

            HashSet<string> added = new();
            availableEmotionList.Clear();

            foreach (var fragment in EBGameManager.instance
                         ._fragmentManager
                         ._fragmentController
                         ._fragments)
            {
                string name = fragment._type.ToString();

                if (added.Add(name))
                {
                    dropdown.CreateNewItem(name, false, true);
                    availableEmotionList.Add(name);
                }
            }

            StartCoroutine(ApplyItemColors());
        }
        // 重新勾选仍存在的情绪项，移除不存在的选择
        private void ApplySavedSelections(HashSet<string> available)
        {
            if (selectedType.Count == 0) return;

            selectedType.RemoveAll(s => !available.Contains(s));

            for (int i = 0; i < dropdown.items.Count; i++)
            {
                string name = dropdown.items[i].itemName;
                bool shouldOn = selectedType.Contains(name);
                if (dropdown.items[i].isOn != shouldOn)
                    dropdown.items[i].isOn = shouldOn;

                if (i < dropdown.itemParent.childCount)
                {
                    Toggle toggle = dropdown.itemParent.GetChild(i).GetComponent<Toggle>();
                    if (toggle != null) toggle.isOn = shouldOn;
                }
            }

            RefreshSelectedList();
            ChangeBottle();
        }
        IEnumerator ApplyItemColors()
        {
            yield return null;   // 等 UI 生成

            for (int i = 0; i < dropdown.items.Count; i++)
            {
                TryParseEmotion(dropdown.items[i].itemName, out var a);

                Transform item = dropdown.itemParent.GetChild(i);

                Image img = item.GetComponent<Image>();

                img.color = EBGameManager.instance._fragmentManager.GetColor(a);
            }
        }
        // 隐藏瓶子 UI 并移除监听
        public void HideBottle()
        {
            HideBottleInternal(false);
        }
        // 投递时隐藏 UI（不清空，等待返回后再清理）
        public void HideBottleForSend()
        {
            HideBottleInternal(true);
        }
        private void HideBottleInternal(bool fromSend)
        {
            DOTween.To(() => canvas.alpha, x => canvas.alpha = x, 0, 1f);
            canvas.interactable = false;
            canvas.blocksRaycasts = false;
            if (isOtherBottle)
            {
                gameObject.SetActive(false);
                Destroy(gameObject, 1f);
                EBGameManager.instance._deepSeaManager._hookController.CloseBottle();
                updateCommentNums();
                getFragment();
            }
            else if (!fromSend && !isOtherBottle && EBGameManager.instance._bottleManager.isBottling == true)
            {
                // 发送后关闭：清空并回到 Idle
                ClearBottle();
                EBGameManager.instance._bottleManager.isBottling = false;
                Debug.Log("重置");
                interactable.enabled = true;
                EBGameManager.instance._deepSeaManager._deepSeaController.changeButton.isInteractable = true;
                EBGameManager.instance._fragmentManager._fragmentController.addToList(FragmentManager.emotionType.Acceptance);
                EBGameManager.instance._achievementManager.AddAcceptanceNum(1);
            }
        }
        private void getFragment()
        {
            if(carryFragments!=null && carryFragments.Count > 0)
            {
                foreach (var emotion in carryFragments)
                {
                    EBGameManager.instance._fragmentManager._fragmentController.addToList(emotion);
                }
            }

        }
        // 简单颜色叠加（平均混合）
        public void setLightColor(Color a, Color? b = null)
        {
            lightHolder.GetChild(0).GetComponent<Light2D>().color = a;
            lightHolder_UI.GetChild(0).GetComponent<Light2D>().color = a;

            if (b.HasValue)
            {
                lightHolder.GetChild(1).GetComponent<Light2D>().color = b.Value;
                lightHolder_UI.GetChild(1).GetComponent<Light2D>().color = b.Value;
            }
        }
        //
        private Color BlendColorHSV(Color a, Color b)
        {
            Color.RGBToHSV(a, out float h1, out float s1, out float v1);
            Color.RGBToHSV(b, out float h2, out float s2, out float v2);

            float h = Mathf.LerpAngle(h1 * 360, h2 * 360, 0.5f) / 360;
            float s = Mathf.Lerp(s1, s2, 0.7f);
            float v = Mathf.Lerp(v1, v2, 0.8f);

            return Color.HSVToRGB(h, s, v);
        }
        // 平滑过渡瓶子颜色（用于双情绪颜色叠加时的渐变效果）
        private void ChangeBottleColorSmooth(Color target)
        {
            bottle.DOColor(target, 0.3f);
            bottle_UI.DOColor(target, 0.3f);
        }
        // 更新对方评论（被 AIChatManager 调用）
        public IEnumerator updateReply(string reply)
        {
            otherComments.text = reply;
            ChangeAnimation(state.Returning);
            yield return new WaitForSeconds(5f);
            showBottle();
        }
        //更新留言次数
        private void updateCommentNums()
        {
            if (myComments.text != null)
            {
                EBGameManager.instance._fragmentManager._fragmentController.addToList(FragmentManager.emotionType.Meet);
                EBGameManager.instance._achievementManager.AddCommentNum(1);
            }

        }

        public void ChangeAnimation(state target)
        {
            if (isOtherBottle) return;
            animator.SetBool(state.Throwing.ToString(), false);
            animator.SetBool(state.Returning.ToString(), false);
            animator.SetBool(state.Idle.ToString(), false);

            animator.SetBool(target.ToString(), true);
        }

        public void ClearBottle()
        {
            if (isOtherBottle) return;
            //HideBottle();
            bottle.sprite = initSkin;
            bottle_UI.sprite = initSkin;
            bottle.color = Color.white;
            bottle_UI.color = Color.white;
            Debug.Log("清空瓶子");
            myStoryInput.text=string.Empty;
            otherComments.text=string.Empty;
            dropdown.gameObject.SetActive(true);
            throwButton.gameObject.SetActive(true);
            fragmentHolder.gameObject.SetActive(false);
            ChangeAnimation(state.Idle);
        }

        public void SendMessage()
        {
            // 1. 先获取去重后的元素（Distinct() 会返回 IEnumerable<string>）
            var distinctItems = selectedType.Distinct().ToList();
            // 2. 清空原列表（readonly 允许修改列表内容，只是不能重新赋值） 
            selectedType.Clear();
            // 3. 将去重后的元素添加回原列表
            selectedType.AddRange(distinctItems);
            carryFragments.Clear();
            chatManager.Send(myStoryInput.text, selectedType,EBGameManager.instance._weatherManager.currentWeather.ToString());
            for(int i=0;i<selectedType.Count;i++)
            {
                TryParseEmotion(selectedType[i], out var a1);
                carryFragments.Add(a1);
                EBGameManager.instance._fragmentManager._fragmentController.removeToList(a1);
            }
        }
        private void showBottle()
        {
            if(isOtherBottle) return;
            canvas.alpha = 1;
            canvas.interactable = true;
            canvas.blocksRaycasts = true;
            dropdown.gameObject.SetActive(false);
            throwButton.gameObject.SetActive(false);
            fragmentHolder.gameObject.SetActive(true);
            ClearFragmentUI();
            EBGameManager.instance._deepSeaManager._deepSeaController.SetupFragments(this, carryFragments);


        } 
        private void ClearFragmentUI()
        {
            for (int i = fragmentHolder.childCount - 1; i >= 0; i--)
            {
                Destroy(fragmentHolder.GetChild(i).gameObject);
            }
        }
    }
    
}
