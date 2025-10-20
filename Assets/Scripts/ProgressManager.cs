using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ProgressManager : MonoBehaviour
{
   public static ProgressManager Instance;

   public Image fillBar;
   private int levelMultiplier;
   private bool once;
   public AudioSource grassCut;
   private void Awake() => Instance = this;

   private void Start()
   {
      levelMultiplier = PlayerPrefs.GetInt("LevelPlay");
   }

   public void RaiseBar()
   {
      var amount = fillBar.fillAmount + 0.05f;
      DOTween.To(()=> fillBar.fillAmount, x=> fillBar.fillAmount = x, amount, 0.5f);

      if(!grassCut.isPlaying)
         grassCut.Play();
      
      if (fillBar.fillAmount >= 1 && !once)
      {
         once = true;
         GameManager.Instance.LevelComplete();
      }
   }

}
