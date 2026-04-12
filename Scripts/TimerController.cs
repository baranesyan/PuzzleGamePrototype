using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField] public float time = 30f;
    public Text timerText;

    void Update()
    {
        if (time > 0)
        {
            time -= Time.deltaTime;

            if (time < 0)
                time = 0;

            timerText.text = Mathf.Ceil(time).ToString();
        }
        
        else
        {
            Time.timeScale = 0f;
        }
    }
}