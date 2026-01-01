using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(LineRenderer))]
public class DynamicRope : MonoBehaviour
{
    public Transform startPoint;
    public Transform endPoint;
    public List<Transform> midPoints;
    public List<float> sagAmounts;
    public float defaultSagAmount = 0.1f;
    public float textureScale = 1.0f;
    public float scrollSpeed = 1.0f;
    public float startWidth = 0.1f;
    public float endWidth = 0.1f;
    public int segmentCount = 20;

    private LineRenderer lineRenderer;
    private Material ropeMaterial;
    private bool isAnimating = false;
    private float animationStartTime = 0f;

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        CreateUniqueMaterial();
        InitializeSagAmounts();
        UpdateRope();
    }

    void OnValidate()
    {
        if (lineRenderer == null)
        {
            lineRenderer = GetComponent<LineRenderer>();
        }
        if (ropeMaterial == null)
        {
            CreateUniqueMaterial();
        }
        InitializeSagAmounts();
        UpdateRope();
    }

    void Update()
    {
        if (!Application.isPlaying)
        {
            UpdateRope();
        }
        else if (isAnimating)
        {
            AnimateTexture();
        }
    }

    void CreateUniqueMaterial()
    {
        if (lineRenderer.sharedMaterial != null)
        {
            ropeMaterial = new Material(lineRenderer.sharedMaterial);
            lineRenderer.material = ropeMaterial;
        }
        else
        {
            //Debug.LogError("No material assigned to the LineRenderer.");
        }
    }

    void UpdateRope()
    {
        if (startPoint == null || endPoint == null)
        {
            Debug.LogError("StartPoint and EndPoint need to be assigned.");
            return;
        }

        List<Vector3> controlPoints = new List<Vector3> { startPoint.position };
        controlPoints.AddRange(midPoints.ConvertAll(midPoint => midPoint.position));
        controlPoints.Add(endPoint.position);

        List<Vector3> positions = new List<Vector3>();
        for (int i = 0; i < controlPoints.Count - 1; i++)
        {
            Vector3 p0 = controlPoints[i];
            Vector3 p1 = controlPoints[i + 1];
            float sag = sagAmounts[i];
            Vector3 mid = (p0 + p1) / 2 + Vector3.down * sag;
            for (int j = 0; j <= segmentCount; j++)
            {
                float t = j / (float)segmentCount;
                Vector3 point = CalculateQuadraticBezierPoint(t, p0, mid, p1);
                positions.Add(point);
            }
        }

        lineRenderer.positionCount = positions.Count;
        lineRenderer.SetPositions(positions.ToArray());

        lineRenderer.startWidth = startWidth;
        lineRenderer.endWidth = endWidth;

        float totalLength = CalculateRopeLength(positions.ToArray());
        if (ropeMaterial != null)
        {
            Vector2 scale = ropeMaterial.mainTextureScale;
            scale.x = totalLength * textureScale;
            ropeMaterial.mainTextureScale = scale;
        }
    }

    Vector3 CalculateQuadraticBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;
        return uu * p0 + 2 * u * t * p1 + tt * p2;
    }

    float CalculateRopeLength(Vector3[] positions)
    {
        float length = 0;
        for (int i = 0; i < positions.Length - 1; i++)
        {
            length += Vector3.Distance(positions[i], positions[i + 1]);
        }
        return length;
    }

    public void StartAnimatingTexture(float duration)
    {
        isAnimating = true;
        animationStartTime = Time.time;
        Invoke("StopAnimatingTexture", duration);
    }

    void StopAnimatingTexture()
    {
        isAnimating = false;
    }

    void AnimateTexture()
    {
        if (ropeMaterial != null)
        {
            float offset = (Time.time - animationStartTime) * scrollSpeed;
            ropeMaterial.SetTextureOffset("_MainTex", new Vector2(offset, 0));
        }
    }

    void InitializeSagAmounts()
    {
        int pointCount = midPoints.Count + 1;
        if (sagAmounts == null || sagAmounts.Count != pointCount)
        {
            sagAmounts = new List<float>(new float[pointCount]);
            for (int i = 0; i < pointCount; i++)
            {
                sagAmounts[i] = defaultSagAmount;
            }
        }
    }
}