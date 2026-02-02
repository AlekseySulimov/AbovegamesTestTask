using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PopupSingleton : MonoBehaviour
{
    [SerializeField] private Image SimplePopupImage;
    [SerializeField] private GameObject SimplePopup; 
    [Space]
    [SerializeField] private GameObject PremiumPopup;
    public static PopupSingleton Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ShowSimplePopup(Sprite sprite)
    {
        SimplePopup.SetActive(true);
        SimplePopupImage.sprite = sprite;
    }

    public void ShowPremiumPopup()
    {
        PremiumPopup.SetActive(true);
    }
}
