using UnityEngine;

public class FringeWidthController : MonoBehaviour
{
    [Header("Reference")]
    public SingleSlitImageSplitter splitter; // drag your main script here
    public Renderer screenRenderer;

    [Header("Fringe Width Control")]
    public float baseTiling = 1f;     // fringe width at 1m
    public float widthMultiplier = 0.25f; // how fast width increases

    void Start()
    {
        if (screenRenderer == null)
            screenRenderer = GetComponent<Renderer>();
    }

    void Update()
    {
        if (splitter == null || screenRenderer == null)
            return;

        int distance = splitter.distance;

        // Fringe width increases with distance
        float xTiling = baseTiling + distance * widthMultiplier;

        // Apply texture scaling
        screenRenderer.material.mainTextureScale =
            new Vector2(xTiling, 1f);
    }
}
