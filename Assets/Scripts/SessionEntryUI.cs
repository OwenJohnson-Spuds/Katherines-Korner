using UnityEngine;
using TMPro;

public class SessionEntryUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI timeText;

    public void Setup(SessionEntry entry)
    {
        titleText.text = entry.title;

        int hours = Mathf.FloorToInt(entry.time / 3600f);
        int minutes = Mathf.FloorToInt((entry.time % 3600f) / 60f);

        if (minutes > 0)
        {
            timeText.text = $"{hours:00}:{minutes:00}";
        }
        else
        {
            int seconds = Mathf.FloorToInt(entry.time % 60f);
            timeText.text = $"{seconds}s";
        }
    }
}

