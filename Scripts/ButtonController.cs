using UnityEngine;

public class ButtonDestroy : MonoBehaviour
{
    public GameObject targetObject; 

    private void OnTriggerEnter(Collider other)
    {
        Destroy(targetObject);
    }
}