using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
//using GameAnalyticsSDK;
using UnityEngine;
using UnityEngine.iOS;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Transform levelsParent;
    public GameObject levelCompletePanel, levelFailedPanel;
    public GameObject[] machines;
    public GameObject loadingPanel;
    public AudioSource BgAudioSource;
    public AudioClip[] bgClips;
    public TMP_Text musicCounter;
    private int clipIndex;
    private int musicAdsCounter;
    private bool firstTime;
    public GameObject musicAdIcon;
    public AudioClip levelWin;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    private void Start()
    {
        musicAdsCounter = 3;
        OpenLevel();
        OpenMachine();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        //SceneManager.LoadScene(1);
    }

    public void OpenLevel()
    {

        if (PlayerPrefs.GetInt("LevelPlay") > 9)
        {
            levelsParent.GetChild(Random.Range(2,9)).gameObject.SetActive(true);
        }
        else
        {
            levelsParent.GetChild(PlayerPrefs.GetInt("LevelPlay")).gameObject.SetActive(true);
        }

        //GameAnalytics.NewProgressionEvent(GAProgressionStatus.Start, "Level_Start_" + PlayerPrefs.GetInt("LevelPlay"));
        TimerScript.Instance.TimeLeft = 260 - (PlayerPrefs.GetInt("LevelPlay") * 20);
    }

    public void NextLevel()
    {
        PlayerPrefs.SetInt("level",Mathf.Clamp(PlayerPrefs.GetInt("level") + 1,0,10));
        PlayerPrefs.SetInt("LevelPlay",PlayerPrefs.GetInt("LevelPlay") + 1);
        loadingPanel.SetActive(true);
        
       
    }

    public void LevelComplete()
    {
        levelCompletePanel.SetActive(true);
        TimerScript.Instance.TimerOn = false;
        BgAudioSource.loop = false;
        BgAudioSource.clip = levelWin;
        BgAudioSource.Play();

        if(AppLovinAndAdmobManager.instance)
            AppLovinAndAdmobManager.instance.ShowInterstitial(AppLovinAndAdmobManager.InterstitialAdPlacement.Play);
        
        if (PlayerPrefs.GetInt("LevelPlay") % 2 == 0)
        {
            Device.RequestStoreReview();
        }

        // GameAnalytics.NewProgressionEvent(GAProgressionStatus.Complete, "Level_Complete_" + PlayerPrefs.GetInt("LevelPlay"));
    }

    public void LevelFail()
    {
        levelFailedPanel.SetActive(true);
        //GameAnalytics.NewProgressionEvent(GAProgressionStatus.Fail, "Level_Fail_" + PlayerPrefs.GetInt("LevelPlay"));
        
        if(AppLovinAndAdmobManager.instance)
            AppLovinAndAdmobManager.instance.ShowInterstitial(AppLovinAndAdmobManager.InterstitialAdPlacement.Play);

    }

    public void Home()
    {
        SceneManager.LoadScene(1);
    }

    public void Retry()
    {
        SceneManager.LoadScene(2);
    }

    void OpenMachine()
    {
        machines[PlayerPrefs.GetInt("machine")].SetActive(true);
    }

    public void OnPause()
    {
        if(AppLovinAndAdmobManager.instance)
            AppLovinAndAdmobManager.instance.ShowInterstitial(AppLovinAndAdmobManager.InterstitialAdPlacement.Play);

    }

    public void MusicChange()
    {
        if (AppLovinAndAdmobManager.instance)
        {
            if (AppLovinAndAdmobManager.instance.RewardChecks(AppLovinAndAdmobManager.RewardedAdPlacement.GetCoins))
            {
                musicAdIcon.SetActive(true);
                CheckMusicAd();
            }
            else
            {
                musicAdIcon.SetActive(false);
            }

        }
        else
        {
            musicAdIcon.SetActive(false);
        }

        if (clipIndex == 2)
        {
            clipIndex = 0;
        }
        else
        {
            clipIndex++;
        }

        BgAudioSource.clip = bgClips[clipIndex];
        BgAudioSource.Play();
    }

    public void CheckMusicAd()
    {
        if(musicCounter.text == "AD")
            AppLovinAndAdmobManager.instance.ShowRewardAd();
        
        if (!firstTime)
        {
            firstTime = true;
            musicCounter.text = "AD";
            return;
        }else
        {
            musicAdsCounter--;
        }

        if (musicAdsCounter == 0)
        {
            musicAdsCounter = 3;
            musicCounter.text = "AD";
        }
        else
        {
            musicCounter.text = musicAdsCounter.ToString();
        }

    }
    

}
