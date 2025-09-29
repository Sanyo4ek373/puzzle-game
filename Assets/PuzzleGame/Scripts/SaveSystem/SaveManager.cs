using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveManager
{
    private readonly string _saveDirectory = Application.persistentDataPath + "/saves/";
    private readonly string _imageSaveDirectory = Application.persistentDataPath + "/images/";

    public void Save<T>(T saveData, string fileName)
    {
        if (!Directory.Exists(_saveDirectory))
            Directory.CreateDirectory(_saveDirectory);

        string jsonData = JsonUtility.ToJson(saveData, true);
        string filePath = _saveDirectory + fileName + ".json";

        File.WriteAllText(filePath, jsonData);
    }

    public T Load<T>(string fileName) where T : new()
    {
        string filePath = _saveDirectory + fileName + ".json";

        if (File.Exists(filePath))
        {
            string jsonData = File.ReadAllText(filePath);
            return JsonUtility.FromJson<T>(jsonData);
        }
        else
        {
            return new T();
        }
    }

    public List<string> GetAllSaves()
    {
        List<string> saves = new();

        if (!Directory.Exists(_saveDirectory))
            Directory.CreateDirectory(_saveDirectory);

        foreach (var file in Directory.GetFiles(_saveDirectory, "*.json"))
        {
            saves.Add(Path.GetFileNameWithoutExtension(file));
        }
        return saves;
    }

    public string SaveTextureAsPNGToPersistent(Texture2D tex, string fileName = null)
    {
        if (string.IsNullOrEmpty(fileName))
            fileName = $"puzzle_image_{DateTime.Now:yyyyMMdd_HHmmss}.png";

        if (!Directory.Exists(_imageSaveDirectory))
            Directory.CreateDirectory(_imageSaveDirectory);


        string filePath = _imageSaveDirectory + fileName;
        File.WriteAllBytes(filePath, tex.EncodeToPNG());

        return filePath;
    }

    public void DeleteSave(string fileName)
    {
        string filePath = _saveDirectory + fileName + ".json";

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }

    public void DeleteImage(string imageName)
    {
        string filePath = _imageSaveDirectory + imageName + ".json";

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}

[Serializable]
public class PuzzlePieceData
{
    public Vector3 Position;
}

[Serializable]
public class PuzzleSaveData
{
    public string ImagePath;
    public int GridSize;
    public string Name;

    public List<PuzzlePieceData> Pieces = new();
}