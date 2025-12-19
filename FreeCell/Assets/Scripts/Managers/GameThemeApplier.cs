using UnityEngine;

public class GameThemeApplier : MonoBehaviour {
    void Start() {
        ApplyTheme();
    }

    public void ApplyTheme() {
        if (ThemeManager.Instance != null) {
            Camera.main.backgroundColor = ThemeManager.Instance.backgroundColor;
        }
    }
}

