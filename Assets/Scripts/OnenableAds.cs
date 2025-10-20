using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnenableAds : MonoBehaviour
{
    private void OnEnable()
    {
        if(AppLovinAndAdmobManager.instance)
            AppLovinAndAdmobManager.instance.ShowInterstitial(AppLovinAndAdmobManager.InterstitialAdPlacement.Play);

    }

   
}
