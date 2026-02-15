using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(XRGrabInteractable))]
public class VRSliderHandle : MonoBehaviour
{
    [Header("Required References")]
    public Slider slider;          // UI Slider
    public Transform minPoint;     // LEFT limit
    public Transform maxPoint;     // RIGHT limit

    [Header("Handle Colors")]
    public Color idleColor = Color.blue;
    public Color hoverColor = Color.white;

    XRGrabInteractable grab;
    Renderer rend;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        rend = GetComponent<Renderer>();

        rend.material.color = idleColor;

        grab.hoverEntered.AddListener(_ => rend.material.color = hoverColor);
        grab.hoverExited.AddListener(_ =>
        {
            if (!grab.isSelected)
                rend.material.color = idleColor;
        });

        grab.selectExited.AddListener(_ => rend.material.color = idleColor);
    }

    void Update()
    {
        if (!grab.isSelected) return;

        // 1️⃣ Clamp handle movement
        Vector3 local = transform.localPosition;
        float minX = minPoint.localPosition.x;
        float maxX = maxPoint.localPosition.x;

        local.x = Mathf.Clamp(local.x, minX, maxX);
        transform.localPosition = local;

        // 2️⃣ Convert position → slider value
        float t = Mathf.InverseLerp(minX, maxX, local.x);
        slider.value = Mathf.Lerp(slider.minValue, slider.maxValue, t);
    }
}
