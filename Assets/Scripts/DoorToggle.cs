using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class DoorToggle : MonoBehaviour
{
    public Animator animator;
    public UIManager ui;

    private bool isOpen = false;

    public void OnSelect(SelectEnterEventArgs args)
    {
        if (animator == null) return;

        isOpen = !isOpen;
        animator.SetBool("IsOpen", isOpen);

        if (ui != null)
        {
            string msg = isOpen ? "Door: Opened" : "Door: Closed";
            ui.ShowHint(msg, 1.5f);
        }
    }
}
