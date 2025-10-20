using UnityEngine;

using UnityEngine.Events;
using UnityEngine.UI;
//using Lofelt.NiceVibrations;

public class FieldsSlider : MonoBehaviour
{
   

    // Singleton pattern
    /* private static FieldsSlider instance;
     public static FieldsSlider Instance
     {
         get
         {
             if (instance == null)
             {
                 instance = FindObjectOfType<FieldsSlider>();
                 if (instance == null)
                 {
                     GameObject obj = new GameObject("LevelCompleteSlider");
                     instance = obj.AddComponent<FieldsSlider>();
                 }
             }
             return instance;
         }
     }*/

    public Slider GameCompleteSlider;
    public float maxValue = 100f;

    public UnityEvent ThirdValueActions;
    public UnityEvent FullValueActions;

    public Text perctentage;
    // Start is called before the first frame update
    void Start()
    {

    }
    
    private void OnEnable()
    {
        GameCompleteSlider.value = 0f;
    }
    public void IncreaseSliderValue(float val)
    {

        if (GameCompleteSlider != null)
        {
            GameCompleteSlider.value += val;
            perctentage.text = Mathf.Floor(GameCompleteSlider.value) + "%";
          
            if (GameCompleteSlider.value >= GameCompleteSlider.value / 3)
            {
                ThirdValueActions?.Invoke();
            }
            if (GameCompleteSlider.value >= 10)
            {
               FullValueActions?.Invoke();
            }
        }
    }
}
