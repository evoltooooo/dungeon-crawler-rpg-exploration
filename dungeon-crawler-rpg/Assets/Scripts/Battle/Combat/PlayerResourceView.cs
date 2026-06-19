using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LostMemories.Combat
{
    public class PlayerResourceView : MonoBehaviour
    {
        [SerializeField] private string resourceName;
        [SerializeField] private Image fillImage;
        [SerializeField] private TMP_Text valueText;

        private int lastCurrent = -1;
        private int lastMax = -1;

        public void Configure(string displayName, Image fill, TMP_Text text)
        {
            resourceName = displayName;
            fillImage = fill;
            valueText = text;
            lastCurrent = -1;
            lastMax = -1;
        }

        public void SetValue(int current, int max)
        {
            max = Mathf.Max(0, max);
            current = Mathf.Clamp(current, 0, max);
            float fillAmount = max > 0 ? current / (float)max : 0f;

            if (current == lastCurrent && max == lastMax)
            {
                ConfigureFillImage();
                if (fillImage != null)
                {
                    fillImage.fillAmount = fillAmount;
                }

                return;
            }

            lastCurrent = current;
            lastMax = max;

            if (fillImage != null)
            {
                ConfigureFillImage();
                fillImage.fillAmount = fillAmount;
            }

            if (valueText != null)
            {
                string prefix = string.IsNullOrWhiteSpace(resourceName) ? string.Empty : $"{resourceName}: ";
                valueText.text = $"{prefix}{current} / {max}";
            }

            OnValueChanged(current, max);
        }

        protected virtual void OnValueChanged(int current, int max)
        {
        }

        private void Reset()
        {
            AutoBindReferences();
        }

        private void Awake()
        {
            AutoBindReferences();
        }

        private void AutoBindReferences()
        {
            if (fillImage == null)
            {
                Transform fill = transform.Find("BarBG/BarFill");
                if (fill == null)
                {
                    fill = transform.Find("Fill");
                }

                if (fill != null)
                {
                    fillImage = fill.GetComponent<Image>();
                }
            }

            if (valueText == null)
            {
                Transform text = transform.Find("ValueText");
                if (text != null)
                {
                    valueText = text.GetComponent<TMP_Text>();
                }
            }

            ConfigureFillImage();
        }

        private void ConfigureFillImage()
        {
            if (fillImage == null)
            {
                return;
            }

            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
            fillImage.fillClockwise = true;
        }
    }
}
