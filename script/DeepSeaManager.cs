
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using Unity.Cinemachine;

namespace emotionBottle
{
    [System.Serializable]
    public class bottle
    {
        [SerializeField] public Sprite bottleSkin;
        [SerializeField] public FragmentManager.emotionType emotionType;
        [TextArea(3, 10)]
        [SerializeField] public string text;
    }

    public class DeepSeaManager : MonoBehaviour
    {
        public bool _isInSea => isInSea;
        public HookController _hookController => hookController;
        public deepSeaController _deepSeaController => deepSeaController;

        [SerializeField] public List<bottle> bottleList = new List<bottle>();
        [SerializeField] public List<GameObject> fisheList = new List<GameObject>();
        [SerializeField] private HookController hookController;
        [SerializeField] private deepSeaController deepSeaController;
        

        [SerializeField] public UnityEvent enterSea;
        [SerializeField] public UnityEvent exitSea;

        private bool isInSea = false;
        private string uiCurrentState;

        private void Start()
        {
            uiCurrentState = "Conch";
            deepSeaController.changeAnimation(uiCurrentState);
        }

        /// <summary>
        /// ����ͳһ�л��ӿ�
        /// </summary>
        public void Sea()
        {
            if (isInSea)
            {
                ExitSea();
            }
            else
            {
                EnterSea();
            }
        }

        private void EnterSea()
        {
            if (isInSea) return;

            isInSea = true;
            enterSea?.Invoke();
            deepSeaController.refreshBottle();
            deepSeaController.refreshFish();
            uiCurrentState = "Fish";
            deepSeaController.changeAnimation(uiCurrentState);
            EBGameManager.instance._audioManager.EnterDeepSeaAudio.Play();
            EBGameManager.instance._audioManager.enterSea();
        }

        public void ExitSea()
        {
            if (!isInSea) return;

            isInSea = false;
            exitSea?.Invoke();
            uiCurrentState = "Conch";
            deepSeaController.changeAnimation(uiCurrentState);
            EBGameManager.instance._audioManager.exitSea();
        }
    }
}
