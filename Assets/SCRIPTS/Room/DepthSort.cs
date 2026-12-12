using UnityEngine;
using UnityEngine.Rendering;

// Top-down depth: whatever stands lower on the screen is drawn in front.
// The 2D renderer sorts by Y (Renderer2D.asset: Transparency Sort Mode = Custom Axis 0,1,0);
// a SortingGroup makes a whole object (all its sprites) sort as one, from the group's position.
// So every standing thing gets a SortingGroup at its FEET: monsters, the hero, the pet, props.
// Flat ground things (ponds, spikes, bog, order <= -1) stay under everything.
public static class DepthSort
{
    private static Sprite shadowSprite;

    // Adds (or reuses) a SortingGroup on this object, sorted with everything else at order 0.
    public static SortingGroup Group(GameObject obj, int order = 0)
    {
        SortingGroup group = obj.GetComponent<SortingGroup>();
        if (group == null) group = obj.AddComponent<SortingGroup>();
        group.sortingOrder = order;
        return group;
    }

    // Creates a "Feet" child at localFeetY under 'root', moves 'body' (the sprite) into it
    // without moving it on screen, and makes it the sorting point. Returns the Feet transform.
    public static Transform MakeFeet(Transform root, Transform body, float localFeetY)
    {
        GameObject feet = new GameObject("Feet");
        feet.transform.SetParent(root, false);
        feet.transform.localPosition = new Vector3(0f, localFeetY, 0f);
        Group(feet);
        body.SetParent(feet.transform, true);
        return feet.transform;
    }

    // A soft dark oval on the ground under 'parent' (its position = the feet), so things don't look like they float.
    public static SpriteRenderer Shadow(Transform parent, float worldWidth, float alpha = 0.35f)
    {
        GameObject go = new GameObject("Shadow");
        go.transform.SetParent(parent, false);
        Vector3 lossy = parent.lossyScale;
        float height = worldWidth * 0.32f;
        go.transform.localPosition = new Vector3(0f, height * 0.15f / Mathf.Max(0.01f, Mathf.Abs(lossy.y)), 0f);
        go.transform.localScale = new Vector3(worldWidth / Mathf.Max(0.01f, Mathf.Abs(lossy.x)), height / Mathf.Max(0.01f, Mathf.Abs(lossy.y)), 1f);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = ShadowSprite;
        sr.color = new Color(0f, 0f, 0f, alpha);
        sr.sortingOrder = -5;   // under the body, inside the group
        return sr;
    }

    // A prop (tree, house, rock...) placed in the world: put it under a sorting point at its base.
    // Returns the holder (destroy the holder to remove the prop).
    public static GameObject WrapProp(GameObject prop, Bounds visible)
    {
        Vector3 basePoint = new Vector3(visible.center.x, visible.min.y + visible.size.y * 0.12f, 0f);
        GameObject holder = new GameObject(prop.name + "_Depth");
        holder.transform.position = basePoint;
        Group(holder);
        prop.transform.SetParent(holder.transform, true);
        // Any prop tall enough to cover a body fades while someone is behind it, so nobody gets hidden
        // (wide low bushes used to swallow monsters whole while their HP bar stayed on top).
        if (visible.size.y >= 0.6f) holder.AddComponent<FadeWhenBehind>().area = visible;
        return holder;
    }

    private static Sprite ShadowSprite
    {
        get
        {
            if (shadowSprite != null) return shadowSprite;
            const int size = 64;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(size / 2f - 0.5f, size / 2f - 0.5f)) / (size / 2f);
                float a = Mathf.Clamp01((1f - d) * 2.2f);   // solid middle, soft edge
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
            texture.Apply();
            shadowSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            return shadowSprite;
        }
    }
}
