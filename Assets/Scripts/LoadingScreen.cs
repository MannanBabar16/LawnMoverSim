using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    public bool isPanelChanging;
    
    public int sceneIndex;
    public Image fillBar;
    public UnityEvent OnLoadingComplete;
    public float waitingTime;
    private void OnEnable()
    {
        fillBar.fillAmount = 0;
        if(isPanelChanging)
            LoadPanel();
        else
            LoadScene();
        
    }
    void LoadScene()
    {
        DOTween.To(()=> fillBar.fillAmount, x=> fillBar.fillAmount = x, 1, waitingTime).OnComplete(() =>
        {
            SceneManager.LoadScene(sceneIndex);
        });
        
    }

    private void LoadPanel()
    {
        DOTween.To(()=> fillBar.fillAmount, x=> fillBar.fillAmount = x, 1, waitingTime).OnComplete(() =>
        {
            OnLoadingComplete?.Invoke();
            gameObject.SetActive(false);
        });
    }
}
