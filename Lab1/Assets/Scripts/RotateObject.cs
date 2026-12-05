using UnityEngine;

public class RotateObject : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(0f, 45f, 0f);

    void Start()
    {
        Debug.Log("MyFirstScene started! Rotating object: " + gameObject.name);
    }

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}