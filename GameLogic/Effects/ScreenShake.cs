using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    public bool ScreenShakeOn;
    public AnimationCurve Curve;
    public float ShakeDuration;

    public IEnumerator ShakeScreen()
	{	
        ScreenShakeOn = true;
        Vector3 StartPosition = transform.localPosition;
        float ElapsedTime = 0f;

        while (ElapsedTime < ShakeDuration)
        {
            ElapsedTime += Time.deltaTime;
            float ShakeStrength = Curve.Evaluate(ElapsedTime / ShakeDuration);
            transform.localPosition = StartPosition + Random.insideUnitSphere;
            yield return null;
        }
        ScreenShakeOn = false;
        transform.localPosition = StartPosition;
	}
}
