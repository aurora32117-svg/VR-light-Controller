using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(XRGrabInteractable))]
public class GrabFeedback : MonoBehaviour
{
    [Header("缩放设置")]
    public float grabbedScaleMultiplier = 1.2f;   // 抓住时略微放大

    [Header("UI 提示（可选）")]
    public UIManager ui;
    public string grabbedMessage = "Grabbed";
    public string releasedMessage = "Released";

    private XRGrabInteractable grab;
    private Vector3 originalScale;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        originalScale = transform.localScale;

        // 代码方式绑定 XR Grab 事件
        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);
    }

    void OnDestroy()
    {
        // 记得解绑（防止销毁时报错）
        if (grab != null)
        {
            grab.selectEntered.RemoveListener(OnGrab);
            grab.selectExited.RemoveListener(OnRelease);
        }
    }

    // 抓起
    private void OnGrab(SelectEnterEventArgs args)
    {
        transform.localScale = originalScale * grabbedScaleMultiplier;

        if (ui != null)
            ui.ShowHint($"{name}: {grabbedMessage}", 1.5f);

        Debug.Log($"{name} grabbed.");
    }

    // 放下
    private void OnRelease(SelectExitEventArgs args)
    {
        transform.localScale = originalScale;

        if (ui != null)
            ui.ShowHint($"{name}: {releasedMessage}", 1.2f);

        Debug.Log($"{name} released.");
    }
}
