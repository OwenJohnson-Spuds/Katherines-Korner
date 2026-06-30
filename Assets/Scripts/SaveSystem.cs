using UnityEngine;
using System.IO;
using UnityEditor;

public class SaveSystem
{
    //this is the file path
    //C:/Users/owenj/AppData/LocalLow/GreatestBoyfriendEver/Katherine's Korner/save.json

    private static string _path = Application.persistentDataPath + "/save.json";
    
    //this is how you write the data to a file
    public static void Save(SaveData data)
    {
        string json = JsonUtility.ToJson(data);
        File.WriteAllText(_path, json);
    }

    //this is how you read the data from the file
    public static SaveData Load()
    {
        //if there is no file, make one
        if (!File.Exists(_path))
            return new SaveData();
        
        string json = File.ReadAllText(_path);
        return JsonUtility.FromJson<SaveData>(json);
    }
}