using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
namespace emotionBottle
{



    public class AudioManager : MonoBehaviour
    {
        private List<AudioSource> weatherAudioList = new List<AudioSource>();
        private readonly Dictionary<AudioSource, float> weatherAudioOriginalVolume = new Dictionary<AudioSource, float>();
        private bool isInSea = false;
        [SerializeField] public AudioSource achievementAudio;
        [SerializeField] public AudioSource FragmentAudio;
        [SerializeField] public AudioSource ThrowBottleAudio;
        [SerializeField] public AudioSource EnterDeepSeaAudio;
        [SerializeField] public AudioSource OpenBottleAudio;
        [SerializeField] public AudioSource HookAudio;
        void Start()
        {
            clearList();
            weatherAudioOriginalVolume.Clear();
            foreach (weatherClass source in EBGameManager.instance._weatherManager.weatherList)
            {
                weatherAudioList.Add(source.weatherAudio);
                if (source.weatherAudio != null && !weatherAudioOriginalVolume.ContainsKey(source.weatherAudio))
                {
                    weatherAudioOriginalVolume.Add(source.weatherAudio, source.weatherAudio.volume);
                }
            }
        }

        // Update is called once per frame
        void Update()
        {

        }
        private void clearList()
        {
            weatherAudioList?.Clear();
        }
        public void changeAudio(AudioSource target)
        {
            const float changeDuration = 3f;
            foreach (AudioSource source in weatherAudioList)
            {
                if (source == null) continue;
                if (!weatherAudioOriginalVolume.ContainsKey(source))
                {
                    weatherAudioOriginalVolume[source] = source.volume;
                }

                DOTween.Kill(source);
                DOTween.To(() => source.volume, x => source.volume = x, 0f, changeDuration)
                    .SetTarget(source)
                    .OnComplete(() =>
                    {
                        if (source != null) source.Stop();
                    });
            }
            if (target != null)
            {
                if (!weatherAudioOriginalVolume.TryGetValue(target, out float original))
                {
                    original = target.volume;
                    weatherAudioOriginalVolume[target] = original;
                }

                float targetVolume = isInSea ? Mathf.Clamp01(original - 0.5f) : original;
                DOTween.Kill(target);
                target.volume = 0f;
                target.Play();
                DOTween.To(() => target.volume, x => target.volume = x, targetVolume, changeDuration)
                    .SetTarget(target);
            }

        }
        public void enterSea()
        {
            if (isInSea) return;
            isInSea = true;
            foreach (AudioSource source in weatherAudioList)
            {
                if (source == null) continue;
                if (!weatherAudioOriginalVolume.ContainsKey(source))
                {
                    weatherAudioOriginalVolume[source] = source.volume;
                }
                DOTween.Kill(source);
                float target = Mathf.Clamp01(weatherAudioOriginalVolume[source] - 0.5f);
                DOTween.To(() => source.volume, x => source.volume = x, target, 2f)
                    .SetTarget(source);
            }
        }
        public void exitSea()
        {
            if (!isInSea) return;
            isInSea = false;
            foreach (AudioSource source in weatherAudioList)
            {
                if (source == null) continue;
                if (!weatherAudioOriginalVolume.TryGetValue(source, out float original))
                {
                    original = source.volume;
                    weatherAudioOriginalVolume[source] = original;
                }
                DOTween.Kill(source);
                DOTween.To(() => source.volume, x => source.volume = x, original, 2f)
                    .SetTarget(source);
            }
        }
    }
}
