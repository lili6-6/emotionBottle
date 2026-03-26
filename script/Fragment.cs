using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace emotionBottle
{
    public class Fragment : Obtain
    {
        public FragmentManager.emotionType _type => type;
        [SerializeField] public FragmentManager.emotionType type;

        [SerializeField] private Flicker flicker;
        [SerializeField] private Animator Animator;
        [SerializeField] public SpriteRenderer sprite;
        [SerializeField] public Image image;
        [SerializeField] public CanvasGroup canvasGroup;
        [SerializeField] private bool isUI;

        private FragmentController fragmentController;
        public void RegistController(FragmentController controller)
        {
            fragmentController = controller;
        }
        private void Start()
        {
            item = gameObject;
            itemDescribe ="获得"+type.ToString()+"碎片";
            //Debug.Log(item+ itemDescribe);
        }
        public void collect()
        {
            GetComponent<Collider2D>().enabled = false;
            flicker.FadeOutLight();
            fadeOut();
            fragmentController.addToList(type);
            EBGameManager.instance._audioManager.FragmentAudio.Play();
            EBGameManager.instance._achievementManager.achievementController.GetST(gameObject);

        }

        public void fadeOut()
        {
            transform.DOScale(Vector3.zero, fragmentController._fadeDuration)
                .OnComplete(() => Destroy(gameObject));
        }

        public void fadeIn()
        {
            transform.DOScale(this.transform.localScale, fragmentController._fadeDuration);
        }

        public void fadeIn_UI()
        {
            if (!isUI) return;

            RectTransform rt = GetComponent<RectTransform>();
            rt.localScale = Vector3.zero;

            rt.DOScale(new Vector3(0.5f, 0.5f, 0.5f),
                fragmentController._fadeDuration)
                .SetEase(Ease.OutBack);
        }
    }
}
