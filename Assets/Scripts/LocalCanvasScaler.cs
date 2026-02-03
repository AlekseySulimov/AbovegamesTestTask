using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class LocalCanvasScaler : MonoBehaviour
{
    public Vector2 referenceResolution = new Vector2(1440, 720);
    public bool matchWidth = true; // false = по высоте

    RectTransform rect;

    void OnEnable()
    {
        rect = GetComponent<RectTransform>();
        Apply();
    }

    void OnRectTransformDimensionsChange()
    {
        Apply();
    }

#if UNITY_EDITOR
    void Update()
    {
        if (!Application.isPlaying)
            Apply();
    }
#endif

    void Apply()
    {
        if (!rect || referenceResolution.x <= 0 || referenceResolution.y <= 0) return;

        transform.localScale = Vector3.one; // 🔥 всегда сбрасываем

        float factor = matchWidth
            ? rect.rect.width / referenceResolution.x
            : rect.rect.height / referenceResolution.y;

        transform.localScale = new Vector3(factor, factor, 1f);
    }
}
