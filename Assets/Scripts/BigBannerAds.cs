using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BigBannerAds : MonoBehaviour
{
    private void OnEnable()
    {
        if(AppLovinAndAdmobManager.instance)
            AppLovinAndAdmobManager.instance.ShowSquare();
    }

    private void OnDisable()
    {
        if(AppLovinAndAdmobManager.instance)
            AppLovinAndAdmobManager.instance.HideSquare();
    }
}
