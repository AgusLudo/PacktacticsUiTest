using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;


public class SaveLoadScript : MonoBehaviour
{
    
    public void SaveData<T>(T data, string fileName)
    {

        string json = JsonUtility.ToJson(data);
        //string jsonString = JsonSerializer.Serialize(weatherForecast);
        string path = Path.Combine(Application.persistentDataPath, fileName);
        File.WriteAllText(path, json);
        //Debug.Log($"Data saved to {path}");
    }
    

    public T LoadData<T>(T defaultData, string fileName)
    {
        string path = Path.Combine(Application.persistentDataPath, fileName);

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            T data = JsonUtility.FromJson<T>(json);
            Debug.Log("Data loaded successfully");
            return data;
        }
        else
        {
            SaveData<T>(defaultData, fileName);
            Debug.LogWarning($"No save file found at {path}");
            return defaultData;
        }
    }
}
