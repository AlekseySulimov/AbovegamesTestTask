using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResponsiveGrid : MonoBehaviour
{
    public GridLayoutGroup grid;

    void Start()
    {
        int columns = Screen.width < 900 ? 2 : 3;
        float spacing = grid.spacing.x;
        float width = ((RectTransform)grid.transform).rect.width;
        float cellSize = (width - spacing * (columns - 1)) / columns;
        grid.cellSize = new Vector2(cellSize, cellSize);
    }
}
