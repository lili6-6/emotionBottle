
using UnityEngine;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;

namespace emotionBottle
{
    [System.Serializable]
    public class achievementClass
    {
        public int achievementID;//�ɾ�ID
        public string achievementName;//�ɾ�����
        public Sprite achievementIcon;//�ɾ�ͼ��
        public string achievementDescription;//�ɾ�����
        public bool isAchieved = false;
    }

    public class AchievementManager : MonoBehaviour
    {
        public AchievementController _achievementController => achievementController;

        [SerializeField]public List<achievementClass> achievementList = new List<achievementClass>();
        [SerializeField] public AchievementController achievementController;
        private int commentNum = 0;
        private int acceptanceNum = 0;
        private int fishNum = 0;
        private Dictionary<FragmentManager.emotionType, int> fragmentNum = new Dictionary<FragmentManager.emotionType, int>();




        public void AddCommentNum(int num)
        {
            commentNum += num;
            if (commentNum >= 3)
            {
                //�����ɾ�
                achievementController.setAchievement(achievementName(FragmentManager.emotionType.Meet.ToString()));
                commentNum = 0;
            }
        }
        public void AddAcceptanceNum(int num)
        {
            acceptanceNum += num;
            if (acceptanceNum >= 2)
            {
                achievementController.setAchievement(achievementName(FragmentManager.emotionType.Acceptance.ToString()));
                acceptanceNum = 0;
            }

        }
        public void AddFishNum(int num)
        {
            fishNum += num;
            if (fishNum >= 3)
            {
                achievementController.setAchievement(achievementName(FragmentManager.emotionType.Fishing.ToString()));
                fishNum = 0;
            }
        }
        public void AddFragmentNum(FragmentManager.emotionType type)
        {
            if (FragmentManager.emotionType.spical.HasFlag(type))
            {
                Debug.Log("������Ƭ������ɾ�ͳ��");
                return;
            }

            int newCount = fragmentNum.GetValueOrDefault(type) + 1;
            fragmentNum[type] = newCount;

            Debug.Log($"������Ƭ��{type} �� {newCount}");

            if (newCount >= 7) // ֻʹ������ֵ���ɾ�����ܣ���������ʵ��Ƭ����
            {
                achievementController.setAchievement(
                    achievementName(type.ToString())
                );
                fragmentNum[type] = 0;
                return;
            }
            fragmentNum[type] = newCount;
        }

        public int achievementName(string name)
        {
            switch (name)
            {
               
                case "Calm":
                    return 1;
                case "Anticipation":
                    return 2;
                case "Joy":
                    return 3;
                case "Sadness":
                    return 4;
                case "Unease":
                    return 5;
                case "Loneliness":
                    return 6;
                case "Hesitation":
                    return 7;
                case "Fatigue":
                    return 8;
                case "Meet":
                    return 9;
                case "Acceptance":
                    return 10;
                case "Fishing":
                    return 11;
                default:
                    return 0;
            }
        }


    }
}
