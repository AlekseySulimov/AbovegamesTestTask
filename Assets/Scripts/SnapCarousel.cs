
using UnityEngine;
using Mathf = UnityEngine.Mathf;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class SnapCarousel : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    public ScrollRect scrollRect;
    public float snapSpeed = 10f;

    float[] positions;
    bool dragging;

    void Start()
    {
        int count = scrollRect.content.childCount;
        positions = new float[count];

        float step = 1f / (count - 1f);
        for (int i = 0; i < count; i++)
            positions[i] = step * i;
    }

    void Update()
    {
        if (dragging) return;

        float nearest = FindNearest(scrollRect.horizontalNormalizedPosition);
        scrollRect.horizontalNormalizedPosition =
            Mathf.Lerp(scrollRect.horizontalNormalizedPosition, nearest, Time.deltaTime * snapSpeed);
    }

    float FindNearest(float pos)
    {
        float min = Mathf.Abs(pos - positions[0]);
        float nearest = positions[0];

        foreach (float p in positions)
        {
            float d = Mathf.Abs(pos - p);
            if (d < min)
            {
                min = d;
                nearest = p;
            }
        }
        return nearest;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        dragging = true;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        dragging = false;
    }
}
