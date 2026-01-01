using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class WallChunkExploder : MonoBehaviour
{
    public bool ExplodeWall = false;
    public bool Exploded = false;
    public float explosionForce = 10f;
    public float explosionRadius = 5f;
    public float upwardsModifier = 1f;
    public float randomTorque = 5f;
    public Vector3 explosionCenterOffset = Vector3.zero;

    // Exposed Rigidbody settings
    public float chunkMass = 1f;
    public float chunkDrag = 0f;
    public float chunkAngularDrag = 0.05f;
    public bool chunkIsKinematic = false;

    public Rigidbody[] chunkRigidbodies;
    private Vector3[] originalPositions;
    private Quaternion[] originalRotations;

    void Awake()
    {
        chunkRigidbodies = GetComponentsInChildren<Rigidbody>();

        if (chunkRigidbodies == null || chunkRigidbodies.Length == 0)
        {
            Debug.LogError("No rigidbodies found in children. Please ensure each chunk has a Rigidbody component.");
            return;
        }

        originalPositions = new Vector3[chunkRigidbodies.Length];
        originalRotations = new Quaternion[chunkRigidbodies.Length];

        for (int i = 0; i < chunkRigidbodies.Length; i++)
        {
            originalPositions[i] = chunkRigidbodies[i].transform.position;
            originalRotations[i] = chunkRigidbodies[i].transform.rotation;
            InitializeRigidbody(chunkRigidbodies[i]);
        }
    }

    private void InitializeRigidbody(Rigidbody rb)
    {
        rb.mass = chunkMass;
        rb.drag = chunkDrag;
        rb.angularDrag = chunkAngularDrag;
        rb.isKinematic = chunkIsKinematic;
    }

    void Update()
    {
        if (ExplodeWall && !Exploded)
        {
            Explode();
        }
    }

    public void Explode()
    {
        foreach (Rigidbody rb in chunkRigidbodies)
        {
            if (rb == null) continue;

            rb.isKinematic = false; // Ensure the rigidbody is not kinematic during explosion
            Vector3 explosionPosition = transform.position + explosionCenterOffset;
            Vector3 forceDirection = (rb.transform.position - explosionPosition).normalized;
            rb.AddForce(forceDirection * explosionForce, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * randomTorque, ForceMode.Impulse);
        }

        Exploded = true;
    }

    [ContextMenu("Reset Wall")]
    public void ResetWall()
    {
        if (chunkRigidbodies == null || originalPositions == null || originalRotations == null)
        {
            Debug.LogError("Cannot reset wall. Please ensure the wall is properly initialized.");
            return;
        }

        for (int i = 0; i < chunkRigidbodies.Length; i++)
        {
            if (chunkRigidbodies[i] == null) continue;

            chunkRigidbodies[i].transform.position = originalPositions[i];
            chunkRigidbodies[i].transform.rotation = originalRotations[i];
            chunkRigidbodies[i].velocity = Vector3.zero;
            chunkRigidbodies[i].angularVelocity = Vector3.zero;
            chunkRigidbodies[i].isKinematic = chunkIsKinematic; // Reset to initial kinematic state
        }

        Exploded = false;
        ExplodeWall = false;
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(WallChunkExploder))]
public class WallChunkExploderEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        WallChunkExploder script = (WallChunkExploder)target;

        if (GUILayout.Button("Explode Wall"))
        {
            script.ExplodeWall = true;
            script.Exploded = false;
        }

        if (GUILayout.Button("Reset Wall"))
        {
            script.ResetWall();
        }
    }
}
#endif
