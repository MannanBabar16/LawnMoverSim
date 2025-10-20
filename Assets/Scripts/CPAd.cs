using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CPAd : MonoBehaviour
{
   public void CpAdClick(string urlStore)
   {
      Application.OpenURL(urlStore);
   }
}
