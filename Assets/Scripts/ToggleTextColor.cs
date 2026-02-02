using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ToggleTextColor : MonoBehaviour
{
    [SerializeField] private  Color SelectedColor ;
    [SerializeField] private Color UnselectedColor;
    private TMP_Text textComponent;

    void Awake()
    {
        textComponent = GetComponent<TMP_Text>();
    }

    public void OnCheck(bool value)
    {
        if (value)
        {
            textComponent.color = SelectedColor;
        }
        else
        {
            textComponent.color = UnselectedColor;
        }
    }
}
