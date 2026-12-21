using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class GrabHoverScale : MonoBehaviour
{
    [Header("Scale")]
    public float scaleMultiplier = 1.3f;   // 指上去时的放大倍数

    [Header("UI (optional)")]
    public UIManager ui;
    public string hoverMessage = "Hovering...";
    public string exitMessage = "";

    private Vector3 originalScale;
    private bool isHovered = false;

    void Awake()
    {
        originalScale = transform.localScale;
    }

    // Hover 进入时调用
    public void OnHoverEntered(HoverEnterEventArgs args)
    {
        if (isHovered) return;
        isHovered = true;

        transform.localScale = originalScale * scaleMultiplier;

        if (ui != null && !string.IsNullOrEmpty(hoverMessage))
            ui.ShowHint($"{name}: {hoverMessage}", 1.2f);

        Debug.Log($"{name}: Hover ENTER -> scaled up");
    }

    // Hover 离开时调用
    public void OnHoverExited(HoverExitEventArgs args)
    {
        if (!isHovered) return;
        isHovered = false;

        transform.localScale = originalScale;

        if (ui != null && !string.IsNullOrEmpty(exitMessage))
            ui.ShowHint($"{name}: {exitMessage}", 1.0f);

        Debug.Log($"{name}: Hover EXIT -> scaled back");
    }
}
