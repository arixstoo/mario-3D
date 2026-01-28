using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject startPanel;
    public GameObject controlePanel;

    public void ShowControlePanel()
    {
        startPanel.SetActive(false);
        controlePanel.SetActive(true);
    }

    public void ShowStartPanel()
    {
        controlePanel.SetActive(false);
        startPanel.SetActive(true);
    }
}
