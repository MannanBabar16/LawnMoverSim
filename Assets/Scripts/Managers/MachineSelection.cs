using System;
using System.Collections;
using System.Collections.Generic;
//using GameAnalyticsSDK;
using UnityEngine;

public class MachineSelection : MonoBehaviour
{
    public GameObject[] machines;
    public GameObject[] machinesLock;

    public GameObject playbtn, rewardBtn;
    private int index = 0;

    private void OnEnable()
    {
        RewardHandler.OnRewardComplete += GiveReward;
    }

    private void OnDisable()
    {
        RewardHandler.OnRewardComplete -= GiveReward;

    }

    private void Start()
    {
        PlayerPrefs.SetInt("machine",0);

        if (PlayerPrefs.HasKey("unlockedMachine"))
        {
            PlayerPrefs.SetInt("unlockedMachine",0);
        }
    }

    public void Next()
    {
        if (index < machines.Length - 1)
        {
            index++;
            machines[index].SetActive(true);
            machines[index - 1].SetActive(false);

            if (PlayerPrefs.GetInt("unlockedMachine") >= index)
            {
                playbtn.SetActive(true);
                rewardBtn.SetActive(false);
                machinesLock[index].SetActive(false);

            }
            else
            {
                playbtn.SetActive(false);
                machinesLock[index].SetActive(true);

                if(AppLovinAndAdmobManager.instance)
                    if(AppLovinAndAdmobManager.instance.RewardChecks(AppLovinAndAdmobManager.RewardedAdPlacement.GetCoins))
                        rewardBtn.SetActive(true);
            }
        }
        PlayerPrefs.SetInt("machine",index);

    }

    public void Previous()
    {
        if (index > 0)
        {
            index--;
            machines[index].SetActive(true);
            machines[index + 1].SetActive(false);
            
            if (PlayerPrefs.GetInt("unlockedMachine") >= index)
            {
                playbtn.SetActive(true);
                rewardBtn.SetActive(false);
                machinesLock[index].SetActive(false);

            }
            else
            {
                playbtn.SetActive(false);
                machinesLock[index].SetActive(true);
                if(AppLovinAndAdmobManager.instance)
                    if(AppLovinAndAdmobManager.instance.RewardChecks(AppLovinAndAdmobManager.RewardedAdPlacement.GetCoins))
                       rewardBtn.SetActive(true);
            }
        }
        PlayerPrefs.SetInt("machine",index);

    }


    public void ShowReward()
    {
        if (AppLovinAndAdmobManager.instance)
        {
            if(AppLovinAndAdmobManager.instance.RewardChecks(AppLovinAndAdmobManager.RewardedAdPlacement.GetCoins))
                AppLovinAndAdmobManager.instance.ShowRewardAd();
        }
    }

    public void GiveReward()
    {
        PlayerPrefs.SetInt("unlockedMachine", PlayerPrefs.GetInt("unlockedMachine") + 1);
       // GameAnalytics.NewProgressionEvent(GAProgressionStatus.Start, "Machine_Purchased_value_" + PlayerPrefs.GetInt("unlockedMachine"));
        playbtn.SetActive(true);
        machinesLock[index].SetActive(false);
        rewardBtn.SetActive(false);

    }
}
