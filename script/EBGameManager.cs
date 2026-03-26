using UnityEngine;

namespace emotionBottle
{


    public class EBGameManager : MonoBehaviour
    {
        public FragmentManager _fragmentManager => fragmentManager;
        public BottleManager _bottleManager => bottleManager;
        public WeatherManager _weatherManager => weatherManager;
        public DeepSeaManager _deepSeaManager => deepSeaManager;
        public AchievementManager _achievementManager => achievementManager;
        public AudioManager _audioManager => audioManager;
        public SeaController _seaController=> seaController;
        [SerializeField] private FragmentManager fragmentManager;
        [SerializeField]private BottleManager bottleManager;
        [SerializeField] private WeatherManager weatherManager;
        [SerializeField] private DeepSeaManager deepSeaManager;
        [SerializeField] private AchievementManager achievementManager;
        [SerializeField] private AudioManager audioManager;

        [SerializeField]private SeaController seaController;

        public static EBGameManager instance;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Destroy(this.gameObject);
            }
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                exitGame();
            }

        }
        private void exitGame()
        {
            # if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            # else 
            Application.Quit();
            # endif
        }
        
    }
}