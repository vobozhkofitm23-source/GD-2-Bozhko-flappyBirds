using UnityEngine;

public class GameHUD : MonoBehaviour
{
    GUIStyle _titleStyle;
    GUIStyle _labelStyle;
    GUIStyle _hintStyle;
    bool _stylesReady;

    void EnsureStyles()
    {
        if (_stylesReady) return;

        _titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 28,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.UpperCenter
        };
        _titleStyle.normal.textColor = Color.white;

        _labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 22,
            fontStyle = FontStyle.Bold
        };
        _labelStyle.normal.textColor = Color.white;

        _hintStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 16,
            alignment = TextAnchor.LowerCenter
        };
        _hintStyle.normal.textColor = new Color(1f, 1f, 1f, 0.75f);

        _stylesReady = true;
    }

    void OnGUI()
    {
        if (NeonPulseGame.Instance == null) return;
        EnsureStyles();

        var game = NeonPulseGame.Instance;
        var state = game.State;

        GUI.Label(new Rect(16, 12, 300, 40), $"РАХУНОК: {game.Score}", _labelStyle);
        GUI.Label(new Rect(16, 44, 300, 40), $"НАЙКРАЩИЙ: {game.BestScore}", _labelStyle);
        GUI.Label(new Rect(16, 76, 300, 40), $"СПРОБИ: {game.AttemptsLeft}", _labelStyle);

        if (state == NeonPulseGame.GameState.Ready)
        {
            GUI.Label(new Rect(0, Screen.height * 0.35f, Screen.width, 50), "ПУЛЬС", _titleStyle);
            GUI.Label(new Rect(0, Screen.height * 0.42f, Screen.width, 40), "Натисни SPACE або ЛКМ", _hintStyle);
        }
        else if (state == NeonPulseGame.GameState.GameOver)
        {
            GUI.Label(new Rect(0, Screen.height * 0.35f, Screen.width, 50), "ПРОГРАШ", _titleStyle);
            GUI.Label(new Rect(0, Screen.height * 0.42f, Screen.width, 40), "Ще одна спроба? SPACE / ЛКМ", _hintStyle);
        }
        else
        {
            GUI.Label(new Rect(0, Screen.height - 36, Screen.width, 30), "↑ SPACE / ЛКМ — імпульс", _hintStyle);
        }
    }
}
