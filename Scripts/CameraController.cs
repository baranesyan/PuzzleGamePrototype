using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform pivot;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
            transform.RotateAround(pivot.position, Vector3.up, -90f);

        if (Input.GetKeyDown(KeyCode.E))
            transform.RotateAround(pivot.position, Vector3.up, 90f);
    }
}
