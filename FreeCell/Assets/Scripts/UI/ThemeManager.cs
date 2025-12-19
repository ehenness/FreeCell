using UnityEngine;

public class ThemeManager : MonoBehaviour {
    public static ThemeManager Instance;

    public Color backgroundColor = Color.gray;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetTheme(Color newColor) {
        backgroundColor = newColor;
    }
}
