using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    private int currentLevel;
    public GameObject[] locks;
    private void Start()
    {
        Init();
    }


    void Init()
    {
        if(!PlayerPrefs.HasKey("level"))
            PlayerPrefs.SetInt("level",1);
        
        currentLevel = Mathf.Clamp(PlayerPrefs.GetInt("level"),0,10);
        PlayerPrefs.SetInt("LevelPlay", currentLevel-1);
        for (int i = 0; i < currentLevel; i++)
        {
            locks[i].SetActive(false);
        }
    }

    public void SelectLevel(int levelNo)
    {
        PlayerPrefs.SetInt("LevelPlay", levelNo);
    }
}
