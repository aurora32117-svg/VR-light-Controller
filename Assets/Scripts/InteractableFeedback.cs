using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class HoverScaleAuto : MonoBehaviour
{
    [Header("Scale")]
    public float scaleMultiplier = 1.3f;   // 放大倍数

    [Header("UI (optional)")]
    public UIManager ui;
    public string hoverMessage = "Hovering...";
    public string exitMessage = "";

    private Vector3 originalScale;
    private bool isHovered = false;
    private XRBaseInteractable interactable;

    void Awake()
    {
        originalScale = transform.localScale;

        // 自动找到当前物体上的任意 XR 交互组件
        interactable = GetComponent<XRBaseInteractable>();

        // 如果没有，就补一个 Simple Interactable
        if (interactable == null)
        {
            interactable = gameObject.AddComponent<XRSimpleInteractable>();
        }

        // 自动监听 Hover 事件
        interactable.hoverEntered.AddListener(OnHoverEntered);
        interactable.hoverExited.AddListener(OnHoverExited);
    }

    void OnDestroy()
    {
        if (interactable != null)
        {
            interactable.hoverEntered.RemoveListener(OnHoverEntered);
            interactable.hoverExited.RemoveListener(OnHoverExited);
        }
    }

    private void OnHoverEntered(HoverEnterEventArgs args)
    {
        if (isHovered) return;
        isHovered = true;

        transform.localScale = originalScale * scaleMultiplier;

        if (ui != null && !string.IsNullOrEmpty(hoverMessage))
            ui.ShowHint($"{name}: {hoverMessage}", 1.2f);

        Debug.Log($"{name}: Hover ENTER -> scaled up");
    }

    private void OnHoverExited(HoverExitEventArgs args)
    {
        if (!isHovered) return;
        isHovered = false;

        transform.localScale = originalScale;

        if (ui != null && !string.IsNullOrEmpty(exitMessage))
            ui.ShowHint($"{name}: {exitMessage}", 1.0f);

        Debug.Log($"{name}: Hover EXIT -> scaled back");
    }
}
