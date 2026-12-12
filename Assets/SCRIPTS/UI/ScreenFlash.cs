using UnityEngine;
using UnityEngine.UI;

// A quick coloured flash over the whole screen (thunder, ice). ScreenFlash.Flash(color, seconds).
public class ScreenFlash : MonoBehaviour
{
    private Image image;
    private Color color;
    private float time, left;

    public static void Flash(Color color, float seconds)
    {
        GameObject canvas = RoomIntro.NewScreenCanvas("ScreenFlash", 60);
        ScreenFlash flash = canvas.AddComponent<ScreenFlash>();
        flash.image = RoomIntro.NewImage("Flash", canvas.transform, null);
        RoomIntro.Stretch(flash.image.rectTransform);
        flash.image.raycastTarget = false;
        flash.color = color;
        flash.image.color = color;
        flash.time = flash.left = Mathf.Max(0.05f, seconds);
    }

    void Update()
    {
        left -= Time.deltaTime;
        image.color = new Color(color.r, color.g, color.b, color.a * Mathf.Clamp01(left / time));
        if (left <= 0f) Destroy(gameObject);
    }
}
