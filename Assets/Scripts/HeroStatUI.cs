using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HeroStatUI : MonoBehaviour
{
    public Slider statSlider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void Initialize(int stat , int maxStat)
    {
        statSlider.maxValue = maxStat;
        statSlider.value = stat;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
