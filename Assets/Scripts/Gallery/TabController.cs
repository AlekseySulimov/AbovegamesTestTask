using UnityEngine;

public enum GalleryFilter { All, Odd, Even }

public class TabController : MonoBehaviour
{
    public GalleryController gallery;

    public void OnAll(bool value)
    {
        if (value)
            gallery.SetFilter(GalleryFilter.All);        
    }


    public void OnOdd(bool value)
    {
        if (value)
            gallery.SetFilter(GalleryFilter.Odd);
    }

    public void OnEven(bool value)
    {
        if (value)
            gallery.SetFilter(GalleryFilter.Even);
    }
}