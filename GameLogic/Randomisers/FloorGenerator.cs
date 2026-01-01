using System.Collections.Generic;
using UnityEngine;

public class FloorGenerator : MonoBehaviour
{
    public List<bool> childrenIncluded = new List<bool>();

    private void OnValidate()
    {
        UpdateChildrenList();
    }

    private void UpdateChildrenList()
    {
        int childCount = transform.childCount;
        while (childrenIncluded.Count < childCount)
        {
            childrenIncluded.Add(true);
        }
        while (childrenIncluded.Count > childCount)
        {
            childrenIncluded.RemoveAt(childrenIncluded.Count - 1);
        }
    }

    public void Randomize()
    {
        Transform[] children = GetIncludedChildren();
        Debug.Log("Randomize called. Included children count: " + children.Length);

        if (children.Length > 0)
        {
            int randomIndex = Random.Range(0, children.Length);
            Debug.Log("Randomize selected index: " + randomIndex);
            ActivateChild(children, randomIndex);
        }
        else
        {
            Debug.LogWarning("No included children found.");
        }
    }

    public void SetFull()
    {
        Transform activeChild = GetActiveChild();
        if (activeChild != null)
        {
            SetChildState(activeChild, true);
        }
    }

    public void SetPlane()
    {
        Transform activeChild = GetActiveChild();
        if (activeChild != null)
        {
            SetChildState(activeChild, false);
        }
    }

    private Transform[] GetIncludedChildren()
    {
        List<Transform> includedChildren = new List<Transform>();

        for (int i = 0; i < transform.childCount; i++)
        {
            if (i < childrenIncluded.Count && childrenIncluded[i])
            {
                includedChildren.Add(transform.GetChild(i));
            }
        }

        return includedChildren.ToArray();
    }

    private void ActivateChild(Transform[] children, int index)
    {
        Debug.Log("Activating child at index: " + index);
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }
        children[index].gameObject.SetActive(true);
    }

    private Transform GetActiveChild()
    {
        foreach (Transform child in transform)
        {
            if (child.gameObject.activeSelf)
            {
                return child;
            }
        }
        return null;
    }

    private void SetChildState(Transform activeChild, bool full)
    {
        if (activeChild.childCount >= 2)
        {
            activeChild.GetChild(0).gameObject.SetActive(!full);
            activeChild.GetChild(1).gameObject.SetActive(full);
        }
    }
}