using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Claybreak
{
    /// <summary>
    /// One row of a menu list (shop item, world): a light card with a title, a detail, an optional color swatch or shape
    /// figure (RT-6t.20: the body tinted with the army's color, D39: the parts tinted with the paint's second color, and the
    /// fixed details over them) and one
    /// button (price, action or a seal when owned). Built by the scene builder, one per catalog entry, so the lists grow
    /// with the data. RT-6t.17: TextMeshPro labels; the button's slab follows its color.
    /// </summary>
    public sealed class ClaybreakListRow : MonoBehaviour
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text detail;
        [SerializeField] private Image swatch;
        [SerializeField] private Image figureBody;
        [SerializeField] private Image figureDetail;
        [SerializeField] private Image figureParts;
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text buttonLabel;

        public bool HasParts => title != null && detail != null && swatch != null && figureBody != null && figureDetail != null
            && figureParts != null && button != null && buttonLabel != null;
        public Button Button => button;
        public TMP_Text ButtonLabel => buttonLabel;

        public void Show(string heading, string line, string action, bool enabled, Color buttonColor)
        {
            gameObject.SetActive(true);
            title.text = heading;
            detail.text = line;
            buttonLabel.text = action;
            button.interactable = enabled;
            button.image.color = buttonColor;
            Shadow slab = button.image.GetComponent<Shadow>();
            if (slab != null)
            {
                slab.effectColor = ClayUi.SlabColor(buttonColor);
            }

            swatch.gameObject.SetActive(false);
            figureBody.gameObject.SetActive(false);
            figureDetail.gameObject.SetActive(false);
            figureParts.gameObject.SetActive(false);
        }

        public void ShowSwatch(Color color)
        {
            swatch.color = color;
            swatch.gameObject.SetActive(true);
        }

        /// <summary>
        /// Shows a shape figure: the body layer in <paramref name="tint"/>, the parts layer in <paramref name="partsTint"/> (D39),
        /// the detail layer over them as drawn.
        /// </summary>
        public void ShowFigure(Sprite body, Sprite parts, Sprite details, Color tint, Color partsTint)
        {
            figureBody.sprite = body;
            figureBody.color = tint;
            figureParts.sprite = parts;
            figureParts.color = partsTint;
            figureDetail.sprite = details;
            figureBody.gameObject.SetActive(body != null);
            figureParts.gameObject.SetActive(parts != null);
            figureDetail.gameObject.SetActive(details != null);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
