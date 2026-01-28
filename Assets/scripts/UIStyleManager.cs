using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIStyleManager : MonoBehaviour
{
    // Apply this script to the GameManager or a UI Manager object

    public Color panelColor = new Color(0.1f, 0.1f, 0.15f, 0.95f); // Sleek Dark Blue
    public Color buttonColor = new Color(0.2f, 0.6f, 1f, 1f); // Nice Blue
    public TMP_FontAsset font; // Assign if you have one, or I will use default

    public void ApplyStyle(GameObject panel)
    {
        if (panel == null) return;

        // 1. Style the Panel Background
        Image bg = panel.GetComponent<Image>();
        if (bg != null)
        {
            bg.color = panelColor;
        }

        // 2. Style Buttons
        Button[] buttons = panel.GetComponentsInChildren<Button>();
        foreach (var btn in buttons)
        {
            Image btnImg = btn.GetComponent<Image>();
            if (btnImg != null)
            {
                btnImg.color = buttonColor;
            }

            // Add Hover effect script if missing
            if (btn.GetComponent<UIButtonEffect>() == null)
            {
                btn.gameObject.AddComponent<UIButtonEffect>();
            }

            // Style Text inside Button
            TextMeshProUGUI btnText = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null)
            {
                btnText.color = Color.white;
                btnText.enableVertexGradient = true;
                btnText.colorGradient = new VertexGradient(Color.white, Color.white, new Color(0.8f, 0.8f, 0.8f), new Color(0.8f, 0.8f, 0.8f));
            }
        }

        // 3. Style Title Texts (Any text that isn't in a button)
        TextMeshProUGUI[] allTexts = panel.GetComponentsInChildren<TextMeshProUGUI>();
        foreach (var txt in allTexts)
        {
            if (txt.GetComponentInParent<Button>() == null)
            {
                // Likely a title or message
                txt.color = Color.white;
                // Add Shadow if missing
                // Note: Standard TMP doesn't use 'Shadow' component usually, but 'Underlay' in shader.
                // We can't easily change shader keywords at runtime without material instance.
                // But we can add a simple Outline component if strictly Unity UI, but TMP handles this itself.
                // We'll just force a nice bright color.
                txt.fontSizeMin = 24;
            }
        }
    }
}
