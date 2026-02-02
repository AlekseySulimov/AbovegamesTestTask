using System.Collections;
using System.Collections.Generic;
using DanielLochner.Assets.SimpleScrollSnap;
using UnityEngine;

public class AutoScrollSnap : MonoBehaviour
{
    [SerializeField] private SimpleScrollSnap scrollSnap;
    [SerializeField] private float interval = 5f;
    [SerializeField] private bool pauseOnInteraction = true;

    private float timer;

    private void Update()
    {
        if (scrollSnap == null) return;

        if (pauseOnInteraction && scrollSnap.Velocity.magnitude > 10f)
        {
            timer = 0f;
            return;
        }

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;

            if (scrollSnap.CenteredPanel >= scrollSnap.NumberOfPanels - 1)
                scrollSnap.GoToPanel(0);
            else
                scrollSnap.GoToNextPanel();
        }
    }
    
}
