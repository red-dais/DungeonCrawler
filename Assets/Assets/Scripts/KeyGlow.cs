using UnityEngine;

public class KeyGlow : MonoBehaviour
{
    public float rotationSpeed = 50f;     // Spin speed
    public float pulseSpeed = 2f;         // Speed of glow pulsing
    public float pulseStrength = 1.5f;    // How strong the pulse is

    private Material keyMaterial;
    private Color baseEmissionColor;

    void Start()
    {
        // Get the material (make sure the key has its own instance, not shared)
        keyMaterial = GetComponent<Renderer>().material;

        // Save base emission color (set it in Inspector, e.g. yellow/gold)
        baseEmissionColor = keyMaterial.GetColor("_EmissionColor");
    }

    void Update()
    {
        // Rotate the key
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

        // Pulse the emission glow
        float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f; // 0 → 1
        Color pulsingColor = baseEmissionColor * Mathf.Lerp(1f, pulseStrength, pulse);
        keyMaterial.SetColor("_EmissionColor", pulsingColor);
    }
}
