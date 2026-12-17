namespace LanternHollow
{
    using UnityEngine;

    // A row of small dots showing the predicted flight path while the bird is dragged.
    public class AimPreview : MonoBehaviour
    {
        private static Sprite dotSprite;
        private SpriteRenderer[] dots;

        // Build the dot objects once and hide them.
        private void Awake()
        {
            int count = (int)Tuning.AimDotCount;
            dots = new SpriteRenderer[count];
            for (int i = 0; i < count; i++)
            {
                var dot = new GameObject("AimDot" + i);
                dot.transform.SetParent(transform, false);
                dot.transform.localScale = Vector3.one * Tuning.AimDotScale;
                var sr = dot.AddComponent<SpriteRenderer>();
                sr.sprite = GetDotSprite();
                sr.sortingOrder = Tuning.AimDotSortingOrder;
                dots[i] = sr;
            }
            Hide();
        }

        // Place the dots along p(t) = start + velocity * t + 0.5 * gravity * t * t.
        public void Show(Vector2 start, Vector2 velocity, float gravityScale)
        {
            Vector2 gravity = Physics2D.gravity * gravityScale;
            for (int i = 0; i < dots.Length; i++)
            {
                float t = (i + 1) * Tuning.AimDotTimeStep;
                Vector2 p = start + velocity * t + 0.5f * gravity * t * t;
                dots[i].transform.position = p;
                dots[i].enabled = p.y > Tuning.AimMinY;
            }
        }

        // Hide every dot.
        public void Hide()
        {
            for (int i = 0; i < dots.Length; i++)
            {
                dots[i].enabled = false;
            }
        }

        // Create a small white circle sprite in code, one unit wide, so no art file is needed.
        private static Sprite GetDotSprite()
        {
            if (dotSprite != null) return dotSprite;
            const int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            float r = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(r - d)));
                }
            }
            tex.Apply();
            dotSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            return dotSprite;
        }
    }
}
