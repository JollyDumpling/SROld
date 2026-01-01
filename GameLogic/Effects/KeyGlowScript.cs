using UnityEngine;

public class KeyGlowScript : MonoBehaviour
{
    Color lerpedColor = Color.white;

    void Update()
    {
        lerpedColor = Color.Lerp(Color.white, Color.black, Mathf.PingPong(Time.time, 1));
    }
}