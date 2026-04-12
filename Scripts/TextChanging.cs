using UnityEngine;
using UnityEngine.UI;

public class TextColorCycle : MonoBehaviour
{
    public Text text;

    void Update()
    {
        float r = Mathf.PingPong(Time.time, 1);
        float g = Mathf.PingPong(Time.time + 1, 1);
        float b = Mathf.PingPong(Time.time + 2, 1);

        text.color = new Color(r, g, b);
    }
}