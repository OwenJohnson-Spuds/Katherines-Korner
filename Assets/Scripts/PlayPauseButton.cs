using UnityEngine;
using UnityEngine.UI;

//this script is on the play/pause button
public class PlayPauseButton : MonoBehaviour
{
    [SerializeField] private Sprite play;
    [SerializeField] private Sprite pause;
    [SerializeField] private TMPro.TextMeshProUGUI _sessionTitle;
    private SessionTimer _sessionTimer;
    private Image _image;
    
    void Start()
    {
        _sessionTimer = FindFirstObjectByType<SessionTimer>();
        _image = GetComponent<Image>();
    }
    
    void Update()
    {
        //instead of checking every frame, we could only check when the bool (_isPaused && _sessionStarted) change
        CheckSprite();
    }

    void CheckSprite()
    {
        if (!_sessionTimer._isPaused && _sessionTimer._sessionStarted)
        {
            _image.sprite = pause;
        }
        else
        {
            _image.sprite = play;
        }
    }
}
