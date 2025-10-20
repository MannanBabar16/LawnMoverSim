using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Player : MonoBehaviour
{

    public ParticleSystem Grass;
    

   
    private void OnTriggerEnter(Collider other)
    {
        string tag = other.gameObject.tag;
        switch (tag)
        {
            case "Grass":

                other.gameObject.GetComponent<DOTweenAnimation>().DOPlay();
                other.gameObject.GetComponent<BoxCollider>().enabled = false;

                if(ProgressManager.Instance)
                   ProgressManager.Instance.RaiseBar();
                Grass.Play();
               

                break;
            default:
                break;
        }

    }

 
}

