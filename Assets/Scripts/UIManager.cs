using System.Collections;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public TMP_Text hintText;
    public float defaultDuration = 1.5f;   // 默认显示时间

    private Coroutine running;

    void Start()
    {
        // 一开始不显示任何文字
        if (hintText != null)
            hintText.text = "";
    }

    // 显示一条提示，几秒后自动清空
    public void ShowHint(string msg, float seconds = -1f)
    {
        if (hintText == null) return;

        if (seconds <= 0f)
            seconds = defaultDuration;

        if (running != null)
            StopCoroutine(running);

        running = StartCoroutine(ShowRoutine(msg, seconds));
    }

    private IEnumerator ShowRoutine(string msg, float seconds)
    {
        hintText.text = msg;
        yield return new WaitForSeconds(seconds);

        // 时间到后清空
        hintText.text = "";
        running = null;
    }

    // 如果想立刻清空（比如在 HoverExit 里调用）
    public void ClearHint()
    {
        if (running != null)
            StopCoroutine(running);

        running = null;

        if (hintText != null)
            hintText.text = "";
    }
}
