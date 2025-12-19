using UnityEngine;

public class GameUI : MonoBehaviour {
    public GameThemeApplier themeApplier; // Drag Main Camera here

    public void SetBlueTheme() {
        Color blue = new Color(26f / 255f, 86f / 255f, 152f / 255f);
        ThemeManager.Instance.SetTheme(blue);
        themeApplier.ApplyTheme(); 
    }

    public void SetGreenTheme() {
        Color green = new Color(27f / 255f, 115f / 255f, 52f / 255f);
        ThemeManager.Instance.SetTheme(green);
        themeApplier.ApplyTheme(); 
    }

    public void SetRedTheme() {
        Color red = new Color(171f / 255f, 60f / 255f, 60f / 255f);
        ThemeManager.Instance.SetTheme(red);
        themeApplier.ApplyTheme(); 
    }

    public GameObject themePanel;
    public void OpenThemePanel() => themePanel.SetActive(true);
    public void CloseThemePanel() => themePanel.SetActive(false);
}

