using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour {
    public GameObject themePanel;
    public GameObject rulesPanel;

    public void PlayGame() {
        SceneManager.LoadScene("Game");
    }


    public void OpenThemePanel() {
        themePanel.SetActive(true);
    }

    public void CloseThemePanel() {
        themePanel.SetActive(false);
    }

    public void OpenRulesPanel() {
        rulesPanel.SetActive(true);
    }

    public void CloseRulesPanel() {
        rulesPanel.SetActive(false);
    }


    // theme buttons
    public void SetBlueTheme() {
        Color blue = new Color(26f/255f, 86f/255f, 152f/255f);
        ThemeManager.Instance.SetTheme(blue);
    }

    public void SetGreenTheme() {
        Color green = new Color(27f/255f, 115f/255f, 52f/255f);
        ThemeManager.Instance.SetTheme(green);
    }

    public void SetRedTheme() {
        Color red = new Color(171f/255f, 60f/255f, 60f/255f);
        ThemeManager.Instance.SetTheme(red);
    }
}
