using UnityEngine;
using UnityEngine.UI;

namespace LostMemories.Combat
{
    // Tempel script ini di GameObject yang sama dengan Image + Animator
    // (PlayerVisual, EnemyVisual, atau Visual di dalam EnemyCard)
    
    [RequireComponent(typeof(Image))]
    public class CharacterVisualScaler : MonoBehaviour
    {
        [Header("Ukuran Target (sesuaikan dengan frame Idle)")]
        [Tooltip("Lebar tampilan karakter yang diinginkan dalam pixel UI")]
        public float targetWidth = 150f;
        [Tooltip("Tinggi tampilan karakter yang diinginkan dalam pixel UI")]
        public float targetHeight = 150f;

        [Header("Referensi ukuran sprite Idle (isi manual)")]
        [Tooltip("Lebar pixel konten frame Idle — cek di Sprite Editor (W)")]
        public float idleSpriteWidth = 17f;
        [Tooltip("Tinggi pixel konten frame Idle — cek di Sprite Editor (H)")]
        public float idleSpriteHeight = 21f;

        [Header("Mode Scaling")]
        [Tooltip(
            "Bounds  = pakai ukuran konten aktual sprite (bounds.size) — lebih akurat untuk Aseprite auto-trim.\n" +
            "Rect    = pakai ukuran frame penuh di spritesheet — cocok kalau semua frame sama besar.\n" +
            "Fixed   = tidak scale sama sekali, pakai targetWidth/Height saja.")]
        public ScaleMode scaleMode = ScaleMode.Bounds;

        public enum ScaleMode { Bounds, Rect, Fixed }

        private Image          image;
        private RectTransform  rectTransform;
        private Sprite         lastSprite;

        // Cache PPU dari sprite pertama yang ditemukan — diasumsikan konsisten 1 karakter
        private float pixelsPerUnit = 0f;

        private void Awake()
        {
            image         = GetComponent<Image>();
            rectTransform = GetComponent<RectTransform>();

            ApplySize(targetWidth, targetHeight);
        }

        private void LateUpdate()
        {
            if (image.sprite == null)   return;
            if (image.sprite == lastSprite) return;

            lastSprite = image.sprite;
            ScaleToMatch(image.sprite);
        }

        private void ScaleToMatch(Sprite sprite)
        {
            float scaleX, scaleY;

            switch (scaleMode)
            {
                case ScaleMode.Bounds:
                {
                    // bounds.size adalah ukuran konten visual dalam unit Unity.
                    // Kalikan dengan pixelsPerUnit untuk dapat ukuran dalam pixel.
                    if (pixelsPerUnit <= 0f)
                        pixelsPerUnit = sprite.pixelsPerUnit;

                    float contentW = sprite.bounds.size.x * pixelsPerUnit;
                    float contentH = sprite.bounds.size.y * pixelsPerUnit;

                    if (contentW <= 0f || contentH <= 0f) return;

                    scaleX = contentW / idleSpriteWidth;
                    scaleY = contentH / idleSpriteHeight;
                    break;
                }
                case ScaleMode.Rect:
                {
                    float spriteW = sprite.rect.width;
                    float spriteH = sprite.rect.height;
                    if (spriteW <= 0f || spriteH <= 0f) return;
                    scaleX = spriteW / idleSpriteWidth;
                    scaleY = spriteH / idleSpriteHeight;
                    break;
                }
                default: // Fixed
                    ApplySize(targetWidth, targetHeight);
                    return;
            }

            // Gunakan scale TERKECIL agar konten tidak overflow keluar box
            // (kebalikan dari sebelumnya yang pakai Max — Max menyebabkan stretch)
            float scale = Mathf.Min(scaleX, scaleY);

            ApplySize(targetWidth * scale, targetHeight * scale);
        }

        private void ApplySize(float w, float h)
        {
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, w);
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,   h);
        }

        public void ResetSize()
        {
            lastSprite = null; // force recalculate saat sprite berikutnya muncul
            ApplySize(targetWidth, targetHeight);
        }
    }
}