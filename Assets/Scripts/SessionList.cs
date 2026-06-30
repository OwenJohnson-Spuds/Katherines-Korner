using UnityEngine;

//this script is on the Session List Panel Game Object and used by the Session List button
public class SessionList : MonoBehaviour
{
    [SerializeField] private GameObject _sessionList;
    [SerializeField] private Transform _sessionListContent;
    [SerializeField] private GameObject _sessionEntryPrefab;
    private bool _listIsOpen;
    
    void Start()
    {
        _sessionList.SetActive(false);
        _listIsOpen = false;
    }

    public void MenuButton()
    {
        _listIsOpen = !_listIsOpen;
        _sessionList.SetActive(_listIsOpen);
        if (_listIsOpen)
        {
            PopulateSessionList();
        }
    }
    
    void PopulateSessionList()
    {
        // Clear old entries
        foreach (Transform child in _sessionListContent) //visit each child
            Destroy(child.gameObject); //destroy each child

        // Load and display
        SaveData data = SaveSystem.Load();
        foreach (SessionEntry entry in data.sessions) //for each entry
        {
            GameObject row = Instantiate(_sessionEntryPrefab, _sessionListContent); //create a copy of prefab
            row.GetComponent<SessionEntryUI>().Setup(entry); //format it properly
        }
    }
}