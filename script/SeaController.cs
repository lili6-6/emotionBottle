using System.Collections;
using UnityEngine;

namespace emotionBottle
{


    public class SeaController : MonoBehaviour
    {
        public enum animationState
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
            //??=10             //??-hesitation
            Sandstorm = 11,     // ɳ����-fatigue
            Snow = 12,         // ѩ-Acceptance
            Dusk = 13,         // �ƻ�-meet

            Fish = 14,
        }
        [SerializeField]public Animator _seaAnimator;

        private animationState _state;
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
        public void changeAnimation(string state)
        {
            int enumLength = System.Enum.GetValues(typeof(animationState)).Length;

            for (int i=0;i< enumLength; i++)
            {
                animationState value =(animationState)System.Enum.GetValues(typeof(animationState)).GetValue(i);

                _seaAnimator.SetBool(value.ToString(), false);
                if (state == "Fish")
                {
                    StartCoroutine(fishAnimation());
                }
            }
            _seaAnimator.SetBool(state, true);
            Debug.Log("��ǰ����" + state);

            
        }
        private IEnumerator fishAnimation()
        {
            _seaAnimator.SetLayerWeight(1, 1f);
            yield return new WaitForSeconds(30f);
            _seaAnimator.SetLayerWeight(1, 0f);
        }
    }
}