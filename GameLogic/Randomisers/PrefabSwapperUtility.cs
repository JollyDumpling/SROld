#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public static class PrefabSwapperUtility
{
    public static void SwapPrefab(GameObject selectedObject, GameObject prefabToSwapWith)
    {
        if (selectedObject == null)
        {
            Debug.LogWarning("No object selected to swap.");
            return;
        }

        if (prefabToSwapWith == null)
        {
            Debug.LogWarning("Prefab to swap with is not assigned.");
            return;
        }

        GameObject newPrefab = PrefabUtility.InstantiatePrefab(prefabToSwapWith) as GameObject;

        if (newPrefab != null)
        {
            Undo.RegisterCreatedObjectUndo(newPrefab, "Swap Prefab");

            newPrefab.transform.position = selectedObject.transform.position;
            newPrefab.transform.rotation = selectedObject.transform.rotation;
            newPrefab.transform.localScale = selectedObject.transform.localScale;

            Undo.DestroyObjectImmediate(selectedObject);
        }
        else
        {
            Debug.LogError("Failed to instantiate new prefab.");
        }
    }
}
#endif
