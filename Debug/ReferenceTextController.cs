using UnityEngine;
using TMPro;

public class ReferenceTextController : MonoBehaviour
{
    public TMP_FontAsset fontAsset;
    public Color textColor = Color.green;
    public float textSize = 36f;
    public TextAlignmentOptions textAlignment = TextAlignmentOptions.Center;

    private void OnValidate()
    {
        // Apply the settings to all child text objects
        foreach (Transform child in transform)
        {
            TextMeshPro textMesh = child.GetComponent<TextMeshPro>();
            if (textMesh != null)
            {
                textMesh.font = fontAsset;
                textMesh.color = textColor;
                textMesh.fontSize = textSize;
                textMesh.alignment = textAlignment;
            }
        }
    }
}
