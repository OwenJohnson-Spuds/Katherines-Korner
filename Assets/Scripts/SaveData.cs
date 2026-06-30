using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    public float _totalTime; //the total time across all sessions
    public List<SessionEntry> sessions = new List<SessionEntry>(); //a list of all submitted sessions (title and time)
}

[System.Serializable]
public class SessionEntry
{
    public string title; //the title of the session
    public float time; //the amount of time of the session
}