using System;
using System.Collections;
using System.Collections.Generic;
//using GameAnalyticsSDK;
using UnityEngine;
using UnityEngine.iOS;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    public GameObject privacyPolicyPanel;
    public GameObject loadingPanel, sceneChangeLoading;
    private void Start()
    {
        if (!PlayerPrefs.HasKey("consent"))
        {
            privacyPolicyPanel.SetActive(true);
            return;
        }

        StartCoroutine(delay());
        
       // GameAnalytics.Initialize();
    }

    IEnumerator delay()
    {
        yield return new WaitForSeconds(0.1f);
        if(AppLovinAndAdmobManager.instance)
            AppLovinAndAdmobManager.instance.ShowBanner();

    }

    public void RateUs()
    {
        //Application.OpenURL("https://play.google.com/store/apps/details?id=com.RedLights.GrassCutting");
        Device.RequestStoreReview();
    }

    public void PlayButton()
    {
        //GameAnalytics.NewProgressionEvent(GAProgressionStatus.Start, "Play_Button");
    }

    public void PrivacyPolicy()
    {
        Application.OpenURL("https://zeeshangul032.blogspot.com/2023/05/privacy-policy.html");
    }
    
    public void Consent(){
         PlayerPrefs.SetInt("consent",1);
    }

    public void StartGame()
    {
        sceneChangeLoading.SetActive(true);
    }

    public void ShowLoading()
    {
        loadingPanel.SetActive(true);
    }
}
