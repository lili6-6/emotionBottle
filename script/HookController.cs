using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace emotionBottle
{
    public enum HookState
    {
        Idle,
        Shooting,
        Returning
    }

    public class HookController : MonoBehaviour
    {
        [SerializeField] private FragmentManager.emotionType needType;
        [Header("引用")]
        [SerializeField] private Transform hookPoint;
        [SerializeField] private LineRenderer hookLine;
        [SerializeField] private Hook hook;
        [SerializeField] private Transform hookTarget;
        [SerializeField] private Animator animator;
        private Rigidbody2D hookRb; // 新增：钩子刚体

        [Header("旋转")]
        [SerializeField] private float rotationSpeed = 1f;
        [SerializeField] private float hookRotation = 80f;

        [Header("发射")]
        [SerializeField] private float shootSpeed = 8f;
        [SerializeField] private float maxDistance = 6f;

        [Header("返回")]
        [SerializeField] private float baseBackSpeed = 8f;
        [SerializeField] private float minBackSpeed = 2f;

        private Vector3 originPos;
        private Vector3 shootDir;
        private float currentBackSpeed;
        private HookState state = HookState.Idle;
        private Tweener autoRotationTween;
        private Transform hookedTarget;
        public bool isShowBottle;

        [Header("鱼抓捕配置")]
        [Tooltip("拉取鱼达到该距离后，触发鱼的逃脱判定")]
        public float fishPullDistanceThreshold = 3f;
        private float _hasPulledDistance; // 已拉取鱼的累计距离
        private Vector2 _lastHookPos; // 上一帧钩子位置，用于计算每帧拉取距离

        #region Unity

        void Awake()
        {
            // 新增：获取/添加刚体并设置为运动学
            hookRb = hook.GetComponent<Rigidbody2D>();
            if (hookRb == null)
                hookRb = hook.gameObject.AddComponent<Rigidbody2D>();
            hookRb.bodyType=RigidbodyType2D.Kinematic;
            hookRb.gravityScale = 0;

            if (hook == null)
                hook = GetComponentInChildren<Hook>();

            if (hook != null)
            {
                hook.OnBottleHit += OnBottleHit;
                hook.OnFishHit += OnFishHit;
            }
        }

        void Start()
        {
            originPos = hook.transform.position;
            currentBackSpeed = baseBackSpeed; // 初始化返回速度
            EnterIdle();
            if (hook != null) _lastHookPos = hook.transform.position;
        }

        void Update()
        {
            if (!CanOperate()) return;

            HandleInput();
            HandleState();
            UpdateLine();
            if (hook != null) _lastHookPos = hook.transform.position;
        }

        #endregion

        #region State Logic
        // 判断是否可以操作钩子
        bool CanOperate()
        {
            if (EBGameManager.instance._deepSeaManager._isInSea && !isShowBottle)
            {
                if (HasAvailableFragment()
    || state == HookState.Shooting
    || state == HookState.Returning)
                {
                    return true;
                }
                //Debug.Log("当前"+needType+"数量为"+ EBGameManager.instance._fragmentManager.GetEmotionsCount(needType)+"缺少足够的碎片，无法使用钩子");
                return false;
            }
                
            else
                return false;
        }
        bool HasAvailableFragment()
        {
            foreach (FragmentManager.emotionType type in System.Enum.GetValues(typeof(FragmentManager.emotionType)))
            {
                if (type == FragmentManager.emotionType.none) continue;
                if (type == FragmentManager.emotionType.spical) continue;   // ← 加在这里

                if (needType.HasFlag(type) &&
                    EBGameManager.instance._fragmentManager.GetEmotionsCount(type) >= 1)
                {
                    return true;
                }
            }
            return false;
        }
        //=> EBGameManager.instance?._deepSeaManager?._isInSea ?? false && !isShowBottle;

        // 输入处理
        void HandleInput()
        {
            
            if (!CanOperate()) return;
            if (state == HookState.Idle && Input.GetMouseButtonDown(0))
            {
                bool isClickOnUI = EventSystem.current.IsPointerOverGameObject();
                if (isClickOnUI) return; // 点击在UI上时不触发钩子发射
                StartShooting();
            }
        }
        // 状态处理
        void HandleState()
        {
            switch (state)
            {
                case HookState.Shooting:
                    // 修复：改用 MovePosition 保证碰撞有效
                    Vector3 nextShootPos = hook.transform.position + shootDir * shootSpeed * Time.deltaTime;
                    hookRb.MovePosition(nextShootPos);

                    if (Vector3.Distance(originPos, hook.transform.position) >= maxDistance)
                    {
                        currentBackSpeed = baseBackSpeed;
                        StartReturning();
                    }
                    break;

                case HookState.Returning:
                    Vector3 dirToOrigin = (originPos - hook.transform.position).normalized;
                    // 修复：返回也用 MovePosition
                    Vector3 nextReturnPos = hook.transform.position + dirToOrigin * currentBackSpeed * Time.deltaTime;
                    hookRb.MovePosition(nextReturnPos);

                    PullTarget();

                    if (Vector3.Distance(hook.transform.position, originPos) < 0.1f)
                        FinishReturn();
                    break;
            }
        }

        #endregion

        #region Hook Logic
        // 碰撞处理
        private void OnBottleHit(Collider2D col)
        {
            if (state != HookState.Shooting) return;
            AttachTarget(col.transform, col.GetComponent<BottleController>()?.weight ?? 1f);
        }
        //
        private void OnFishHit(Collider2D col)
        {
            if (state != HookState.Shooting) return;
            AttachTarget(col.transform, col.GetComponent<fishController>()?.weight ?? 1f);
            col.GetComponent<fishController>().BeCaught();
        }
        //抓住目标
        void AttachTarget(Transform target, float weight)
        {
            hookedTarget = target;
            currentBackSpeed = Mathf.Max(baseBackSpeed / weight, minBackSpeed);
            StartReturning();
        }
        // 拉动目标
        // 完善后的拉取目标方法
        void PullTarget()
        {
            if (hookedTarget == null || hook == null) return;

            Rigidbody2D rb = hookedTarget.GetComponent<Rigidbody2D>();
            if (rb == null) return;

            // 1. 计算当前帧钩子拉取的距离（勾子移动的距离 = 本次拉取的距离）
            float framePullDistance = Vector2.Distance(hook.transform.position, _lastHookPos);
            // 2. 获取目标鱼的控制器（判断是否是鱼目标）
            fishController fish = hookedTarget.GetComponent<fishController>();

            if (fish != null)
            {
                // ===== 处理【鱼目标】：累计距离+达到阈值触发逃脱 =====
                _hasPulledDistance += framePullDistance;

                // 当累计拉取距离达到阈值，触发鱼的逃脱判定
                if (_hasPulledDistance >= fishPullDistanceThreshold)
                {
                    bool isEscape=fish.EscapeHook();
                    _hasPulledDistance = 0; // 重置累计距离
                    if (isEscape) // 用初始速度判断是否逃脱成功
                    {
                        Debug.Log("鱼逃脱成功！");
                        //ResetFishPhysics(rb);
                        hookedTarget = null;
                        return; // 逃脱成功，不再执行后续拉回逻辑
                    }
                }
            }
            //Debug.Log("拉回目标");
           

            // 通用拉回逻辑：鱼逃脱失败 / 非鱼目标，执行拉回
            rb.gravityScale = 0;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0;
            rb.MovePosition(hookTarget.position);
        }
        // 完成返回
        void FinishReturn()
        {
            hookRb.MovePosition(originPos); // 修复：复位也用 MovePosition
            EnterIdle();

            if (hookedTarget == null) return;

            if (hookedTarget.TryGetComponent(out BottleController bottle))
            {
                EBGameManager.instance._achievementManager.achievementController.GetST(hookedTarget.gameObject);
                ShowBottle();
            }
               
            else if (hookedTarget.TryGetComponent(out fishController fish))
            {
                EBGameManager.instance._achievementManager.achievementController.GetST(hookedTarget.gameObject);
                GetFish();
            }
                

            hookedTarget = null;
        }

        #endregion

        #region State Transitions
        //进入待机状态
        void EnterIdle()
        {
            state = HookState.Idle;
            changeAnimation(state);
            autoRotationTween?.Kill();
            hook.GetComponent<Transform>().localRotation = Quaternion.Euler(0, 0, -hookRotation);

            autoRotationTween = hook.GetComponent<Transform>().DOLocalRotate(
                new Vector3(0, 0, hookRotation),
                10f / rotationSpeed
            ).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
        }
        //开始发射
        void StartShooting()
        {
            state = HookState.Shooting;
            changeAnimation(state);
            autoRotationTween?.Kill();
            shootDir = -hook.GetComponent<Transform>().up.normalized; // 方向保持你原来的逻辑
            hook.ResetDetector();
            var type = GetConsumeType();
            if (type.HasValue)
            {
                EBGameManager.instance._fragmentManager._fragmentController.removeToList(type.Value);
                Debug.Log("消耗碎片：" + type.Value);
            }
            Debug.Log("消耗碎片");
        }
        FragmentManager.emotionType? GetConsumeType()
        {
            foreach (FragmentManager.emotionType type in System.Enum.GetValues(typeof(FragmentManager.emotionType)))
            {
                if (type == FragmentManager.emotionType.none) continue;
                if (type == FragmentManager.emotionType.spical) continue;   // ← 这里也要加

                if (needType.HasFlag(type) &&
                    EBGameManager.instance._fragmentManager.GetEmotionsCount(type) >= 1)
                {
                    return type;
                }
            }
            return null;
        }
        //开始返回
        void StartReturning()
        {
            state = HookState.Returning;
            changeAnimation(state);
            EBGameManager.instance._audioManager.HookAudio.Play();
        }

        #endregion

        #region Visual
        // 更新钩线位置
        void UpdateLine()
        {
            if (hookLine == null) return;
            hookLine.SetPosition(0, hookPoint.position);
            hookLine.SetPosition(1, hook.transform.position);
        }

        #endregion

        #region Public Hooks
        // 显示瓶子
        void ShowBottle()
        {
            isShowBottle = true;
            hookedTarget?.GetComponent<BottleController>()?.ShowBottle();
        }
        // 获取鱼
        void GetFish()
        {
            EBGameManager.instance._fragmentManager._fragmentController.addToList(hookedTarget.GetComponent<fishController>().fishType);
            EBGameManager.instance._achievementManager.AddFishNum(1);
            hookedTarget.gameObject .SetActive(false);
            Destroy(hookedTarget.gameObject, 2f); // 延迟销毁，给玩家一个看到鱼被抓住的机会
        }
        // 关闭瓶子
        public void CloseBottle()
        {
            isShowBottle = false;
            EnterIdle();
            //hookedTarget?.GetComponent<BottleController>()?.HideBottle();
        }

        #endregion
        // 切换动画状态
        public void changeAnimation(HookState state)
        {
            animator.SetBool(HookState.Idle.ToString(), false);
            animator.SetBool(HookState.Returning.ToString(), false);
            animator.SetBool(HookState.Shooting.ToString(),false);

            animator.SetBool(state.ToString(), true);
        }
    }
}