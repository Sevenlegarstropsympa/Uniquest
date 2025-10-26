using UnityEngine;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;

public class savecontrol : MonoBehaviour
{
    private string saveLocation;

    void Start()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "sauvegarde.json");
    }

    public void SaveGame()
    {
        SaveData saveData = new SaveData
        {
            playerPos = GameObject.FindGameObjectWithTag("Player").transform.position,
            limitmap = FindObjectOfType<CinemachineConfiner2D>().BoundingShape2D.gameObject.name
        };

        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
    }

    public void LoadGame()
    {
        if (File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));
            GameObject.FindGameObjectWithTag("Player").transform.position = saveData.playerPos;
            FindObjectOfType<CinemachineConfiner2D>().BoundingShape2D = GameObject.Find(saveData.limitmap).GetComponent<PolygonCollider2D>();
        }
        else
        {
            SaveGame();
        }
    }
}


