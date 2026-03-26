
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace emotionBottle
{
    /// <summary>
    /// AI manager：控制收发消息
    /// </summary>
    public class AIChatManager : MonoBehaviour
    {
        public ChatClient _client => client;
        [SerializeField] private ChatClient client;

        [TextArea(3, 20)]
        [SerializeField] public string systemMessage;

        [SerializeField] private BottleController bottleController;

        private string emotions;

        // 外部调用入口（不改）
        public void Send(string text, List<string> emotion,string weather)
        {
            emotions = BuildEmotionString(emotion);
            string finalPrompt = BuildTargetFinalPrompt(text, weather);
            StartCoroutine(SendCoroutine(finalPrompt));
        }

        // 拼情绪字符串（内部拆清楚）
        private string BuildEmotionString(List<string> emotion)
        {
            if (emotion == null || emotion.Count == 0)
                return string.Empty;

            if (emotion.Count == 1)
                return emotion[0];

            return emotion[0] +"和"+ emotion[1];
        }

        // 给聊天对象的最终提示词
        public string BuildTargetFinalPrompt(string userInput,string weather)
        {
            return
$@"{systemMessage}
当前天气为：{weather}
以下是玩家选择的情绪碎片：{emotions}

以下是玩家输入：{userInput}";
        }

        // 内部协程
        private IEnumerator SendCoroutine(string prompt)
        {
            Debug.Log("[AI Prompt]\n" + prompt);

            yield return client.SendPrompt(
                prompt,
                reply =>
                {
                    Debug.Log("[AI Reply]\n" + reply);
                    StartCoroutine(bottleController.updateReply(reply));
                },
                error =>
                {
                    Debug.LogError("AI 请求失败: " + error);
                }
            );
        }
    }
}
