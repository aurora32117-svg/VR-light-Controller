using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ScaleInteractable : MonoBehaviour
{
    [Header("缩放设置")]
    public float scaleMultiplier = 1.3f;     // 放大倍数

    [Header("UI 提示（可选）")]
    public UIManager ui;
    public string hoverMessage = "Hovering...";
    public string exitMessage = "";

    private Vector3 originalScale;
    private bool isHovered = false;

    void Awake()
    {
        // 记录初始缩放
        originalScale = transform.localScale;
    }

    // 射线指上来：放大 + UI 提示
    public void OnHoverEntered(HoverEnterEventArgs args)
    {
        if (isHovered) return;
        isHovered = true;

        transform.localScale = originalScale * scaleMultiplier;

        if (ui != null && !string.IsNullOrEmpty(hoverMessage))
            ui.ShowHint($"{name}: {hoverMessage}", 1.2f);
    }

    // 射线移开：恢复原大小 + UI 提示（可选）
    public void OnHoverExited(HoverExitEventArgs args)
    {
        if (!isHovered) return;
        isHovered = false;

        transform.localScale = originalScale;

        if (ui != null && !string.IsNullOrEmpty(exitMessage))
            ui.ShowHint($"{name}: {exitMessage}", 1.0f);
    }
}