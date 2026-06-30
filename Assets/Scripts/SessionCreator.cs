using UnityEngine;
using TMPro;
using UnityEngine.UI;

//this script is on an empty game object
public class SessionCreator : MonoBehaviour
{
    [SerializeField] private GameObject sessionCreatorPanel;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Button newSessionButton;
    [SerializeField] private Button discardTitleButton;
    [SerializeField] private Button submitTitleButton;
    [SerializeField] private TextMeshProUGUI _sessionTitle;
    
    private SessionTimer _sessionTimer;
    
    void Start()
    {
        newSessionButton.onClick.AddListener(SessionCreatorButton);
        discardTitleButton.onClick.AddListener(CloseMenu);
        submitTitleButton.onClick.AddListener(SetSessionTitle);
        
        _sessionTimer = FindFirstObjectByType<SessionTimer>();
        sessionCreatorPanel.SetActive(false);
    }

    void SessionCreatorButton()
    {
        // open panel, reset text, activate input field
        if (_sessionTimer._isPaused)
        {
            sessionCreatorPanel.SetActive(true);
            inputField.text = "";
            inputField.ActivateInputField();
        }
    }

    void CloseMenu()
    {
        sessionCreatorPanel.SetActive(false);
    }

    void SetSessionTitle()
    {
        //set text, ignore bad text, set title, turn off panel
        string text = inputField.text;
        if (string.IsNullOrEmpty(text)) return;
        
        _sessionTimer.DiscardSession();//reset session
        _sessionTitle.text = text; //set the text
        _sessionTimer._currentSessionTitle = text; //tell the session list what the title is
        _sessionTimer._sessionStarted = true; // start the session
        sessionCreatorPanel.SetActive(false); // turn off the creator panel
        _sessionTimer._sessionSubmitionPanel.SetActive(true); //show play button panel
    }
    
    public void ResetSessionTitle()
    {
        _sessionTitle.text = "Start New Session";
    }
    
    void Update()
    {
        
    }
}
