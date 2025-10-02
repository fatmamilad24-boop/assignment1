using UnityEngine;

public class RotateCube : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(10f, 20f, 30f);

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
