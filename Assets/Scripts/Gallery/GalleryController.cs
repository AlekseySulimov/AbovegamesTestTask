using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class GalleryController : MonoBehaviour
{
    public ScrollRect scroll;
    public GridLayoutGroup grid;
    public ImageCell prefab;
    public ImageLoader loader;

    const int totalImages = 66;
    const int bufferRows = 0;

    List<int> filtered = new();
    List<ImageCell> pool = new();

    float cellHeight;
    int columns;
    int maxBuiltIndex = -1;

    void Start()
    {
        columns = grid.constraintCount;
        cellHeight = grid.cellSize.y + grid.spacing.y;

        SetFilter(GalleryFilter.All);
        scroll.onValueChanged.AddListener(_ => UpdateVisible());
    }

    public void SetFilter(GalleryFilter filter)
    {
        filtered.Clear();
        for (int i = 1; i <= totalImages; i++)
        {
            if (filter == GalleryFilter.All ||
               (filter == GalleryFilter.Odd && i % 2 == 1) ||
               (filter == GalleryFilter.Even && i % 2 == 0))
                filtered.Add(i);
        }

        foreach (var cell in pool)
            cell.gameObject.SetActive(false);

        maxBuiltIndex = -1;

        ResizeContent();
        UpdateVisible(true);
    }

    void ResizeContent()
    {
        int rows = Mathf.CeilToInt((float)filtered.Count / columns);
        float height = rows * cellHeight;
        grid.GetComponent<RectTransform>().sizeDelta =
            new Vector2(0, height);
    }

    void UpdateVisible(bool force = false)
    {
        float scrollY = grid.GetComponent<RectTransform>().anchoredPosition.y;
        float viewportHeight = scroll.viewport.rect.height;

        int firstRow = Mathf.Max(0, Mathf.FloorToInt(scrollY / cellHeight) - bufferRows);
        int lastRow = Mathf.CeilToInt((scrollY + viewportHeight) / cellHeight) + bufferRows;

        int lastIndexNeeded = Mathf.Min(filtered.Count - 1,
            lastRow * columns + (columns - 1));

        for (int i = maxBuiltIndex + 1; i <= lastIndexNeeded; i++)
            BuildCell(i);

        maxBuiltIndex = Mathf.Max(maxBuiltIndex, lastIndexNeeded);
    }

    void BuildCell(int index)
    {
        if (index >= pool.Count)
        {
            var cell = Instantiate(prefab, grid.transform);
            pool.Add(cell);
        }

        var c = pool[index];
        c.gameObject.SetActive(true);
        c.SetPremiumBadge();

        int imageNumber = filtered[index];
        string url = $"http://data.ikppbb.com/test-task-unity-data/pics/{imageNumber}.jpg";

        if (c.imageId != imageNumber)
        {
            c.imageId = imageNumber;
            c.SetPremiumBadge();
            loader.DownloadImage(url, c.image);
        }
    }
}
