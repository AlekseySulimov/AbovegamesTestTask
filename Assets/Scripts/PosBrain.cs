using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PosBrain : MonoBehaviour
{
    public Vector2 posBanner;

    public Vector2 sizeBanner;
    
    public Vector2 posElement;

    public Vector2 sizeElement;
    
    [ContextMenu("Place object") ]
    public void PlaceObject()
    {
        Vector2 bannerCenter = new Vector2(sizeBanner.x / 2, sizeBanner.y / 2);
        Vector2 bannerPosFromCenter = new Vector2(posBanner.x + bannerCenter.x, posBanner.y + bannerCenter.y);
        
        Vector2 ElementCenter = new Vector2( sizeElement.x / 2, sizeElement.y / 2);
        Vector2 ElementPosFromCenter = new Vector2(posElement.x + ElementCenter.x, posElement.y + ElementCenter.y);
        
        
        Vector2 result = new Vector2(ElementPosFromCenter.x - bannerPosFromCenter.x, bannerPosFromCenter.y - ElementPosFromCenter.y);
        GetComponent<RectTransform>().localPosition = result;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
