using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class ColliderPointer2D : MonoBehaviour
{
    [Header("设置")]
    [Tooltip("鼠标按下后拖拽的目标Transform")]
    [SerializeField] private Transform draggingTarget;
    [Tooltip("鼠标按下后，需要多少秒开始拖拽")]
    [SerializeField] private float draggingStartDamping = 0.5f;
    [Tooltip("鼠标松开后，需要多少秒完成丢放")]
    [SerializeField] private float draggingStopDamping = 0.2f;

    [Header("事件")]
    public UnityEvent OnClicked;
    public UnityEvent OnHover;
    public UnityEvent OnExit;
    public UnityEvent OnDragged;
    public UnityEvent OnDropped;

    [Header("调试")]
    public bool enableDebugger = false;

    // 状态
    public bool IsHoverTriggered { get; private set; }
    private bool isMousePressed;
    private bool isDragging;

    // Coroutine管理
    private Coroutine startDraggingCoroutine;
    private Coroutine stopDraggingCoroutine;

    private Collider2D _collider2D;

    private void Awake()
    {
        _collider2D = GetComponent<Collider2D>();
    }

    private void Update()
    {
        // 悬停检测
        if (!enabled) return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        bool isOver = _collider2D == Physics2D.OverlapPoint(mousePos);

        if (isOver && !IsHoverTriggered)
            OnMouseEnter();
        else if (!isOver && IsHoverTriggered)
            OnMouseExit();

        // 拖拽持续更新
        if (isDragging && draggingTarget)
            draggingTarget.position = mousePos;
    }

    #region 鼠标事件

    public void OnMouseDown()
    {
        if (!enabled) return;

        isMousePressed = true;

        if (!isDragging && draggingTarget)
        {
            if (startDraggingCoroutine != null) StopCoroutine(startDraggingCoroutine);
            startDraggingCoroutine = StartCoroutine(StartDraggingSequence());
        }
    }

    public void OnMouseUp()
    {
        if (!enabled) return;

        isMousePressed = false;

        if (isDragging && draggingTarget)
        {
            if (stopDraggingCoroutine != null) StopCoroutine(stopDraggingCoroutine);
            stopDraggingCoroutine = StartCoroutine(StopDraggingSequence());
        }

        // 点击判定：鼠标按下和松开都在 collider 上
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        if (_collider2D == Physics2D.OverlapPoint(mousePos))
            OnMouseClicked();
    }

    public void OnMouseEnter()
    {
        if (!enabled || IsHoverTriggered) return;

        IsHoverTriggered = true;
        if (enableDebugger) Debug.Log(name + " 鼠标悬停");
        OnHover?.Invoke();
    }

    public void OnMouseExit()
    {
        if (!enabled || !IsHoverTriggered) return;

        IsHoverTriggered = false;
        if (enableDebugger) Debug.Log(name + " 鼠标离开");
        OnExit?.Invoke();
    }

    private void OnMouseClicked()
    {
        if (enableDebugger) Debug.Log(name + " 鼠标点击");
        OnClicked?.Invoke();
    }

    #endregion

    #region 拖拽逻辑

    private IEnumerator StartDraggingSequence()
    {
        float timer = 0f;
        while (timer < draggingStartDamping)
        {
            if (!isMousePressed) yield break; // 中途放开鼠标取消
            timer += Time.deltaTime;
            yield return null;
        }

        isDragging = true;
        if (enableDebugger) Debug.Log(name + " 开始拖拽");
        OnDragged?.Invoke();
    }

    private IEnumerator StopDraggingSequence()
    {
        float timer = 0f;
        while (timer < draggingStopDamping)
        {
            if (isMousePressed) yield break; // 鼠标仍按下则取消丢放
            timer += Time.deltaTime;
            yield return null;
        }

        isDragging = false;
        if (enableDebugger) Debug.Log(name + " 丢放完成");
        OnDropped?.Invoke();
    }

    #endregion
}
