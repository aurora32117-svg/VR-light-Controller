using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ToggleLight : MonoBehaviour
{
    private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

    public Light targetLight;
    public UIManager ui;

    [SerializeField] private Renderer lampGlow;

    private MaterialPropertyBlock glowProperties;

    private void Start()
    {
        if (targetLight != null)
            UpdateGlow(targetLight.enabled);
    }

    public void OnSelect(SelectEnterEventArgs args)
    {
        if (targetLight == null)
        {
            Debug.LogWarning($"{name}: targetLight is NULL!");
            return;
        }

        bool isOn = !targetLight.enabled;
        targetLight.enabled = isOn;
        UpdateGlow(isOn);
        Debug.Log($"{name}: ToggleLight called. targetLight.enabled = {isOn}");

        if (ui != null)
            ui.ShowHint(isOn ? "Lamp: Light ON" : "Lamp: Light OFF", 1.5f);
    }

    private void UpdateGlow(bool isOn)
    {
        if (lampGlow == null)
            return;

        Material material = lampGlow.sharedMaterial;
        if (material == null || !material.HasProperty(EmissionColor))
            return;

        if (glowProperties == null)
            glowProperties = new MaterialPropertyBlock();

        lampGlow.GetPropertyBlock(glowProperties, 0);
        glowProperties.SetColor(EmissionColor, isOn ? material.GetColor(EmissionColor) : Color.black);
        lampGlow.SetPropertyBlock(glowProperties, 0);
    }
}
