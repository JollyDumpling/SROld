using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public enum TileType
{
    Wall,
    Floor
}

[ExecuteInEditMode]
public class ModularSnapTool : MonoBehaviour
{
    public float gizmoSize = 0.5f;
    public float displayRange = 10f;
    public TileType tileType = TileType.Wall;
    public float horizontalSnap = 1f;
    public float verticalSnap = 1f;

    public Vector3[] GetDirections()
    {
        return tileType == TileType.Wall
            ? new Vector3[] { Vector3.left, Vector3.right, Vector3.up, Vector3.down }
            : new Vector3[] { Vector3.left, Vector3.right, Vector3.forward, Vector3.back };
    }

    public float GetSnapDistance(Vector3 direction)
    {
        if (direction == Vector3.up || direction == Vector3.down)
            return verticalSnap;
        return horizontalSnap;
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(ModularSnapTool))]
public class ModularSnapToolEditor : Editor
{
    private ModularSnapTool snapTool;
    private GameObject ghostObject;
    private Material ghostMaterial;

    private void OnEnable()
    {
        snapTool = (ModularSnapTool)target;
        CreateGhostMaterial();
    }

    private void OnDisable()
    {
        DestroyGhost();
        DestroyGhostMaterial();
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        if (GUILayout.Button("Update Prefab"))
        {
            PrefabUtility.ApplyPrefabInstance(snapTool.gameObject, InteractionMode.UserAction);
        }
    }

    private void OnSceneGUI()
    {
        if (Camera.current == null) return;
        float distanceToCamera = Vector3.Distance(snapTool.transform.position, Camera.current.transform.position);
        if (distanceToCamera > snapTool.displayRange) return;

        bool isHovering = false;
        Vector3 hoverPosition = Vector3.zero;

        foreach (Vector3 dir in snapTool.GetDirections())
        {
            Vector3 worldDir = snapTool.transform.TransformDirection(dir);
            Vector3 gizmoPosition = snapTool.transform.position + worldDir * snapTool.GetSnapDistance(dir);

            Handles.color = Color.blue;
            if (Handles.Button(gizmoPosition, Quaternion.identity, snapTool.gizmoSize, snapTool.gizmoSize, Handles.SphereHandleCap))
            {
                CreateDuplicates(dir);
            }

            // Check if mouse is hovering over the gizmo
            if (HandleUtility.DistanceToCircle(gizmoPosition, snapTool.gizmoSize) < snapTool.gizmoSize)
            {
                isHovering = true;
                hoverPosition = gizmoPosition;
            }
        }

        // Update ghost object
        if (isHovering)
        {
            ShowGhost(hoverPosition);
        }
        else
        {
            HideGhost();
        }

        // Force the scene view to update
        if (isHovering)
        {
            SceneView.RepaintAll();
        }
    }

    private void CreateDuplicates(Vector3 direction)
    {
        GameObject[] selectedObjects = Selection.gameObjects;
        List<GameObject> newObjects = new List<GameObject>();

        foreach (GameObject originalObject in selectedObjects)
        {
            ModularSnapTool originalSnapTool = originalObject.GetComponent<ModularSnapTool>();
            if (originalSnapTool == null) continue;

            GameObject prefab = PrefabUtility.GetCorrespondingObjectFromSource(originalObject);

            if (prefab != null)
            {
                GameObject newObject = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
                if (newObject != null)
                {
                    Vector3 worldDir = originalSnapTool.transform.TransformDirection(direction);
                    float snapDistance = originalSnapTool.GetSnapDistance(direction);
                    newObject.transform.position = originalSnapTool.transform.position + worldDir * snapDistance;
                    newObject.transform.rotation = originalSnapTool.transform.rotation;
                    newObject.transform.localScale = originalSnapTool.transform.localScale;
                    newObject.transform.SetParent(originalSnapTool.transform.parent);

                    CopyChildrenState(originalObject, newObject);

                    newObjects.Add(newObject);
                    Undo.RegisterCreatedObjectUndo(newObject, "Create Duplicate");
                }
            }
            else
            {
                Debug.LogWarning($"Object {originalObject.name} is not a prefab instance. Please create a prefab first.");
            }
        }

        if (newObjects.Count > 0)
        {
            Selection.objects = newObjects.ToArray();
        }
    }

    private void CopyChildrenState(GameObject source, GameObject destination)
    {
        destination.SetActive(source.activeSelf);

        Transform[] sourceChildren = source.GetComponentsInChildren<Transform>(true);
        Transform[] destChildren = destination.GetComponentsInChildren<Transform>(true);

        for (int i = 1; i < sourceChildren.Length && i < destChildren.Length; i++)
        {
            destChildren[i].localPosition = sourceChildren[i].localPosition;
            destChildren[i].localRotation = sourceChildren[i].localRotation;
            destChildren[i].localScale = sourceChildren[i].localScale;
            destChildren[i].gameObject.SetActive(sourceChildren[i].gameObject.activeSelf);
        }
    }

    private void CreateGhostMaterial()
    {
        ghostMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        ghostMaterial.SetFloat("_Surface", 1); // 0 = Opaque, 1 = Transparent
        ghostMaterial.SetFloat("_Blend", 0); // 0 = Alpha, 1 = Premultiply, 2 = Additive, 3 = Multiply
        ghostMaterial.SetFloat("_ZWrite", 0); // 0 = Off, 1 = On
        ghostMaterial.SetFloat("_Cull", 2);   // 0 = Off, 1 = Front, 2 = Back
        ghostMaterial.SetColor("_BaseColor", new Color(0.5f, 0.5f, 1f, 0.5f));
        ghostMaterial.EnableKeyword("_ALPHAPREMULTIPLY_ON");
        ghostMaterial.renderQueue = 3000;
    }

    private void DestroyGhostMaterial()
    {
        if (ghostMaterial != null)
        {
            DestroyImmediate(ghostMaterial);
        }
    }

    private void ShowGhost(Vector3 position)
    {
        if (ghostObject == null)
        {
            GameObject prefab = PrefabUtility.GetCorrespondingObjectFromSource(snapTool.gameObject);
            if (prefab != null)
            {
                ghostObject = Instantiate(prefab);
                ghostObject.name = "Ghost Preview";
                Renderer[] renderers = ghostObject.GetComponentsInChildren<Renderer>();
                foreach (Renderer renderer in renderers)
                {
                    Material[] materials = new Material[renderer.sharedMaterials.Length];
                    for (int i = 0; i < materials.Length; i++)
                    {
                        materials[i] = ghostMaterial;
                    }
                    renderer.sharedMaterials = materials;
                }
                // Disable all components except renderers
                Component[] components = ghostObject.GetComponentsInChildren<Component>();
                foreach (Component component in components)
                {
                    if (!(component is Transform) && !(component is Renderer))
                    {
                        if (component is Behaviour behaviour)
                            behaviour.enabled = false;
                    }
                }
            }
        }

        if (ghostObject != null)
        {
            ghostObject.transform.position = position;
            ghostObject.transform.rotation = snapTool.transform.rotation;
            ghostObject.SetActive(true);
        }
    }

    private void HideGhost()
    {
        if (ghostObject != null)
        {
            ghostObject.SetActive(false);
        }
    }

    private void DestroyGhost()
    {
        if (ghostObject != null)
        {
            DestroyImmediate(ghostObject);
        }
    }
}
#endif
