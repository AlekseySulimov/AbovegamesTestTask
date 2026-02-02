using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class ImageLoader : MonoBehaviour
{
    Dictionary<string, Sprite> cache = new();

    public void DownloadImage(string url, Image target)
    {
        if (cache.TryGetValue(url, out var sprite))
        {
            target.sprite = sprite;
            return;
        }

        StartCoroutine(Load(url, target));
    }

    IEnumerator Load(string url, Image target)
    {
        using var req = UnityWebRequestTexture.GetTexture(url);
        yield return req.SendWebRequest();

        var tex = DownloadHandlerTexture.GetContent(req);
        var sprite = Sprite.Create(tex,
            new Rect(0, 0, tex.width, tex.height),
            new Vector2(.5f, .5f));

        cache[url] = sprite;
        target.sprite = sprite;
    }
}