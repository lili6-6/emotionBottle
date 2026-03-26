using Unity.Cinemachine;
using UnityEngine;

namespace emotionBottle
{
    public class fishController : Obtain
    {
        // ״̬ö��
        public enum State
        {
            Swim,
            BeCaught
        }

        [Header("�������")]
        [SerializeField] private Animator animator;
        [SerializeField] private Rigidbody2D rb; // ��ĸ��壨����أ�
        [Header("����Ƭ")]
        [SerializeField] public FragmentManager.emotionType fishType;
        [Header("�����")]
        [Range(0.2f, 2f)]
        [SerializeField] public float weight = 1f; // 1 = ��׼����
        [Range(0.5f, 3f)]
        [SerializeField] private float baseSwimSpeed = 1f; // ������Ӿ�ٶ�
        [Range(0.2f, 1.5f)]
        [SerializeField] private float speedVariation = 0.5f; // �ٶȱ仯���ȣ�ʱ��ʱ����
        [Range(5f, 15f)]
        [SerializeField] private float speedChangeInterval = 3f; // �ٶȱ仯������룩
        [Range(5f, 20f)]
        [SerializeField] private float turnBackChance = 10f; // �۷����ʣ�%��
        [Range(3f, 10f)]
        [SerializeField] private float turnBackInterval = 5f; // ����۷��ļ��

        [Header("�����߽����á���������¶����巽����ԡ�")]
        [SerializeField] private CinemachineCamera targetCamera; // ֱ�ӱ�¶��֧���ֶ�����+�ⲿ��ֵ
        [SerializeField] private float sceneBoundOffset = 2f; // ���޸�����30f��2f������2D����ߴ硿
        [SerializeField] private float maxSwimY = -15f; // �����ε����Y�߶�

        private deepSeaController dsController;
        public void setDeepSeaController(deepSeaController controller)
        {
            dsController = controller;
        }
        // �ⲿ��ֵ���ʱ���������¼���߽硾���������Awakeִ�й������⡿
        public void setCamera(CinemachineCamera targetCam)
        {
            targetCamera = targetCam;
            CalculateSceneBounds(); // ��ֵ�����̼��㣬��֤�߽���Ч
        }

        private Vector2 sceneBounds; // �����߽�
        private State currentState;
        private Vector2 swimDirection; // �����ζ�����
        private float currentSwimSpeed; // ��ǰʵʱ�ٶȣ�ʱ��ʱ����
        private float nextSpeedChangeTime; // �´��ٶȱ仯ʱ��
        private float nextTurnBackCheckTime; // �´μ���۷�ʱ��

        // ����������ϣ���Ż����ܣ�
        private static readonly int SwimHash = Animator.StringToHash("Swim");
        private static readonly int BeCaughtHash = Animator.StringToHash("BeCaught");

        private float minX, maxX;
        private float minY, maxY;


        void Awake()
        {
            // ���ø��壨�ؼ�����Ӿʱ��Dynamic����֤�����ƶ���
            rb.gravityScale = 0;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.bodyType = RigidbodyType2D.Dynamic;

        }

        void Start()
        {
            item = gameObject;
            itemDescribe = "获得Fish碎片";

            // ��������Startʱ���¼���߽磬�����ֶ�����/�ⲿ��ֵ�����
            if (targetCamera != null) CalculateSceneBounds();
            else Debug.LogWarning("���targetCameraδ��ֵ����ͨ����������setCamera������ֵ");

            // ��ʼ��״̬
            currentState = State.Swim;
            changeAnimation(currentState);

            // ���ģ���������λ�ó�ʼ���ζ���������ң��ҡ���
            InitSwimDirectionBySpawnPos();

            // ��ʼ���ٶȺ�ʱ��
            currentSwimSpeed = baseSwimSpeed;
            nextSpeedChangeTime = Time.time + Random.Range(speedChangeInterval * 0.5f, speedChangeInterval);
            nextTurnBackCheckTime = Time.time + Random.Range(turnBackInterval * 0.5f, turnBackInterval);
        }

        void Update()
        {
            if (currentState != State.Swim) return;

            // ����Ƿ���Ҫ���ٶȣ�ʱ��ʱ����
            CheckSpeedVariation();

            // ����Ƿ���Ҫ����۷�
            CheckRandomTurnBack();

            // ����Ƿ��γ������߽�
            CheckOutOfBounds();
        }

        void FixedUpdate()
        {
            if (currentState != State.Swim) return;

            // ����֡�����ζ������ȶ���
            HandleSwimMovement();
        }

        #region �����߼�
        /// <summary>
        /// ��������λ�ó�ʼ���ζ����������ң��Ҳ����
        /// </summary>
        private void InitSwimDirectionBySpawnPos()
        {
            // ��ȡ����λ�õ�X�ᣬ�Աȳ������ģ�0�㣩
            if (transform.position.x < 0)
            {
                // ��������� �� �����Σ�X=1��Y���С��Χ��
                swimDirection = new Vector2(1f, Random.Range(-0.3f, 0.3f)).normalized;
            }
            else
            {
                // �������Ҳ� �� �����Σ�X=-1��Y���С��Χ��
                swimDirection = new Vector2(-1f, Random.Range(-0.3f, 0.3f)).normalized;
            }

            // ��ʼ������
            UpdateFishScale(swimDirection.x);
        }

        /// <summary>
        /// �޸�������CinemachineCamera(Lens)�ı߽����+����ǿ��+��ֵ����
        /// </summary>
        private void CalculateSceneBounds()
        {
            if (targetCamera == null) return;

            Vector3 camPos = targetCamera.transform.position;

            float halfHeight = targetCamera.Lens.OrthographicSize;
            float halfWidth = halfHeight * targetCamera.Lens.Aspect;

            // ���Ҽ� buffer
            minX = camPos.x - halfWidth - sceneBoundOffset;
            maxX = camPos.x + halfWidth + sceneBoundOffset;

            // �ϣ��ϸ����������ӱ߽�
            maxY = camPos.y + halfHeight;

            // �£��� buffer
            minY = camPos.y - halfHeight - sceneBoundOffset;
        }



        /// <summary>
        /// ������Ӿ�ƶ��߼���ʱ��ʱ����
        /// </summary>
        private void HandleSwimMovement()
        {
            if (transform.position.y > maxSwimY)
            {
                Vector3 pos = transform.position;
                pos.y = maxSwimY;
                transform.position = pos;

                // ���ø߶Ⱥ󣬷��������²����游
                float xDir = Mathf.Abs(swimDirection.x) < 0.01f
                    ? (Random.value < 0.5f ? -1f : 1f)
                    : Mathf.Sign(swimDirection.x);
                swimDirection = new Vector2(xDir, -Random.Range(0.2f, 0.6f)).normalized;
                UpdateFishScale(swimDirection.x);
            }

            // Ӧ��ʵʱ�ٶȺͷ���
            rb.linearVelocity = swimDirection * currentSwimSpeed;
        }

        /// <summary>
        /// ����ٶȱ仯��ʱ��ʱ����
        /// </summary>
        private void CheckSpeedVariation()
        {
            if (Time.time < nextSpeedChangeTime) return;

            // �ڻ����ٶȡ��仯������������ٶ�
            currentSwimSpeed = Random.Range(baseSwimSpeed - speedVariation, baseSwimSpeed + speedVariation);
            // �����ٶ���Сֵ�����⾲ֹ
            currentSwimSpeed = Mathf.Max(currentSwimSpeed, 0.1f);

            // �����´��ٶȱ仯ʱ�䣨��������
            nextSpeedChangeTime = Time.time + Random.Range(speedChangeInterval * 0.5f, speedChangeInterval * 1.5f);
        }

        /// <summary>
        /// ����۷���⣨�ζ����л����λ�ȥ��
        /// </summary>
        private void CheckRandomTurnBack()
        {
            if (Time.time < nextTurnBackCheckTime) return;

            // ����ж��Ƿ��۷���0~100������� < �۷����ʣ�
            if (Random.Range(0f, 100f) < turnBackChance)
            {
                // ��תX���򣨺��ģ��λ�ȥ����Y���򱣳�С��Χ���
                swimDirection = new Vector2(-swimDirection.x, Random.Range(-0.3f, 0.3f)).normalized;
                // ���³���
                UpdateFishScale(swimDirection.x);
            }

            // �����´μ��ʱ��
            nextTurnBackCheckTime = Time.time + Random.Range(turnBackInterval * 0.5f, turnBackInterval * 1.5f);
        }

        /// <summary>
        /// ����Ƿ��γ������߽磬����������
        /// </summary>
        private void CheckOutOfBounds()
        {
            Vector3 pos = transform.position;

            if (pos.x < minX || pos.x > maxX ||
                pos.y < minY || pos.y > maxY)
            {
                Destroy(gameObject);
            }
        }



        /// <summary>
        /// ����������ţ�����x����ת��
        /// </summary>
        /// <param name="xDir">x����-1��1�ң�</param>
        private void UpdateFishScale(float xDir)
        {
            Vector3 newScale = transform.localScale;
            newScale.x = xDir >= 0 ? Mathf.Abs(newScale.x) : -Mathf.Abs(newScale.x);
            transform.localScale = newScale;
        }

        /// <summary>
        /// �����ѹ��ӻָ���Ӿ״̬
        /// </summary>
        public bool EscapeHook()
        {
            float threshold = Random.Range(0f, 1f);
            if (threshold < 0.5)
            {
                Debug.Log("������ʧ�ܣ�");
                return false; // 50%��������ʧ��
            }
            currentSwimSpeed *= 1.5f;
            Swim();
            Debug.Log("�����ѳɹ����ָ���Ӿ��");
            return true;
        }
        #endregion

        #region ״̬����
        /// <summary>
        /// �л�����Ӿ״̬
        /// </summary>
        public void Swim()
        {
            currentState = State.Swim;
            changeAnimation(currentState);

            // �ָ�������ƣ�Dynamic���������ƶ���
            rb.bodyType = RigidbodyType2D.Dynamic;
            // ���³�ʼ�����򣨷�ֹ���������ң�
            InitSwimDirectionBySpawnPos();
            currentSwimSpeed = baseSwimSpeed;
        }

        /// <summary>
        /// �л���������״̬
        /// </summary>
        public void BeCaught()
        {
            currentState = State.BeCaught;
            changeAnimation(currentState);

            // ֹͣ�ƶ�����������
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        /// <summary>
        /// �л�����״̬
        /// </summary>
        private void changeAnimation(State state)
        {
            if (animator == null) return;

            animator.SetBool(SwimHash, false);
            animator.SetBool(BeCaughtHash, false);

            switch (state)
            {
                case State.Swim:
                    animator.SetBool(SwimHash, true);
                    break;
                case State.BeCaught:
                    animator.SetBool(BeCaughtHash, true);
                    break;
            }
        }
        #endregion

        #region Gizmos�������ã���ȫ���޸����༭������+ǿ�ƻ���+���ӻ��Ż���
        void OnDrawGizmos()
        {
            if (targetCamera == null) return;

            CalculateSceneBounds();

            Gizmos.color = Color.red;

            Vector3 center = new Vector3(
                (minX + maxX) * 0.5f,
                (minY + maxY) * 0.5f,
                0
            );

            Vector3 size = new Vector3(
                maxX - minX,
                maxY - minY,
                0.1f
            );

            Gizmos.DrawWireCube(center, size);
        }

        #endregion
    }
}
