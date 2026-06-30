using UnityEngine;
using UnityEngine.UI;

//this script is on an empty game object, and is used by the Play/Pause Button
public class SessionTimer : MonoBehaviour
{
    public bool _isPaused = true;
    public bool _sessionStarted = false;
    public string _currentSessionTitle = "";
    
    [SerializeField] private TMPro.TextMeshProUGUI _sessionTimer;
    [SerializeField] private TMPro.TextMeshProUGUI _totalTimer;
    [SerializeField] public GameObject _sessionSubmitionPanel;
    [SerializeField] private Button submitSessionButton;
    [SerializeField] private Button discardSessionButton;
    
    //make submit and discard session buttons change the session started bool
    
    private float _sessionTime = 0f;
    private SaveData _data;
    
    private SessionCreator _sessionCreator;
    
    void Awake()
    {
        _data = SaveSystem.Load();
        _totalTimer.text = FormatTime(_data._totalTime);
        _sessionCreator = FindFirstObjectByType<SessionCreator>();
        _sessionSubmitionPanel.SetActive(false);
    }

    void Update()
    {
        if (_sessionStarted && !_isPaused)
        {
            PassTime();
        }
    }

    void OnApplicationQuit()
    {
        _data._totalTime += _sessionTime;
        SaveSystem.Save(_data);
    }

    string FormatTime(float time)
    {
        string retVal;
        int hours = Mathf.FloorToInt(time / 3600f);
        int minutes = Mathf.FloorToInt((time % 3600f) / 60f);

        if (minutes > 0)
        {
            retVal =  $"{hours:00}:{minutes:00}";
        }
        else
        {
            int seconds = Mathf.FloorToInt(time % 60f);
            retVal =  $"{seconds}s";
        }
        return retVal;
    }

    void PassTime()
    {
        _sessionTime += Time.deltaTime;
        _sessionTimer.text = FormatTime(_sessionTime);
    }
    
    //this function runs when you click the pause button
    public void PlayPause()
    {
        _isPaused = !_isPaused;
    }
    
    public void SubmitSession()
    {
        //stop the session, update _data, save _data, reset session title and timer
        _data._totalTime += _sessionTime;
        _totalTimer.text = FormatTime(_data._totalTime);
        _data.sessions.Add(new SessionEntry{title = _currentSessionTitle, time = _sessionTime});
        SaveSystem.Save(_data);
        DiscardSession();
    }

    public void DiscardSession()
    {
        _sessionStarted = false;
        _isPaused = true;
        _sessionCreator.ResetSessionTitle();
        _sessionTime = 0f;
        _sessionTimer.text = "0s";
        _sessionSubmitionPanel.SetActive(false);
    }
}