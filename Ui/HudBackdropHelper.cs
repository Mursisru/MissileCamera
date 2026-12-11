using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MissileCamera
{
    internal static class HudBackdropHelper
    {
        private static Sprite? _whiteSprite;

        private readonly struct TextWidthCacheEntry
        {
            internal TextWidthCacheEntry(string text, int fontSize, float width)
            {
                Text = text;
                FontSize = fontSize;
                Width = width;
            }

            internal string Text { get; }
            internal int FontSize { get; }
            internal float Width { get; }
        }

        private static readonly Dictionary<int, TextWidthCacheEntry> TextWidthCache = new Dictionary<int, TextWidthCacheEntry>();

        internal static Sprite GetWhiteSprite()
        {
            if (_whiteSprite != null)
                return _whiteSprite;

            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            _whiteSprite = Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 100f);
            return _whiteSprite;
        }

        internal static void Reset()
        {
            _whiteSprite = null;
            TextWidthCache.Clear();
        }

        internal static Image CreateBackdrop(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.transform.SetAsFirstSibling();

            Image image = go.GetComponent<Image>();
            image.sprite = GetWhiteSprite();
            image.type = Image.Type.Simple;
            image.raycastTarget = false;
            image.material = null;
            return image;
        }

        internal static void StretchToBlock(Image backdrop)
        {
            if (backdrop == null)
                return;

            RectTransform rt = backdrop.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            float alpha = Mathf.Clamp01(MissileCameraHudConfig.LabelBackgroundAlpha);
            backdrop.enabled = alpha > 0.001f;
            if (!backdrop.enabled)
                return;

            Color fill = MissileCameraHudConfig.LabelBackgroundColor;
            fill.a = alpha;
            backdrop.color = fill;
        }

        internal static void InvalidateTextWidthCache() => TextWidthCache.Clear();

        internal static float MeasureTextWidth(Text text)
        {
            // preferredWidth uses Text's cached generator with unconstrained width.
            // Measuring one label does not require moving it or flushing every canvas.
            return text == null || string.IsNullOrEmpty(text.text) ? 0f : text.preferredWidth;
        }
    }
}
