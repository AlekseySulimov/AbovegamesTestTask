using System;
using UnityEngine;
using UnityEngine.UI;

public class ImageCell : MonoBehaviour
{
    public Image image;
    public int imageId = -1;
    public Button btn;
    
    [SerializeField] private GameObject premiumBadge;
    private bool isPremium;

    public void SetPremiumBadge()
    {
        if (imageId % 4 == 0) // Индексы: 0, 4, 8, 12, ...
        {
            premiumBadge.SetActive(true);
            isPremium = true;
        }
        else
        {
            premiumBadge.SetActive(false);
            isPremium = false;
        }

    }

    private void Awake()
    {
        btn.onClick.AddListener(ShowPopup);
        
    }

    private void OnEnable()
    {
        btn.onClick.AddListener(ShowPopup);
    }

    private void OnDestroy()
    {
        btn.onClick.RemoveAllListeners();
    }

    private void OnDisable()
    {
        btn.onClick.RemoveAllListeners(); 
    }

    private void ShowPopup()
    {
        if (!isPremium)
        {
            PopupSingleton.Instance.ShowSimplePopup(image.sprite);
        }
        else
        {
            PopupSingleton.Instance.ShowPremiumPopup();
        }
    }
}