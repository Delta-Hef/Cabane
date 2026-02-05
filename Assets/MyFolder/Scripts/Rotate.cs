using UnityEngine;

public class RotateText3D : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(0, 50f, 0); 

    void Update()
    {
        // Rotate around local axes
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
