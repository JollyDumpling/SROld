using UnityEngine;
using System.Collections;

public class FloatingObject : MonoBehaviour
{
    public float floatHeight = 1f;
    public float bounceSpeed = 1f;
    public float rotationSpeed = 1f;

    void Update()
    {
        // Calculate float position based on Perlin noise
        float yPos = floatHeight * Mathf.PerlinNoise(Time.time * bounceSpeed, 0f);
        transform.position = new Vector3(transform.position.x, yPos, transform.position.z);

        // Rotate the object
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}
