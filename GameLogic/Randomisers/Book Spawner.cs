using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BookSpawner : MonoBehaviour
{
    public GameObject[] BookCollections; // Array of book prefabs
    public Material[] BookColors; // Array of book materials
    public Material[] TrimmedBookColors; // Array of trimmed book materials
    public bool Trimmed; // Flag to determine if books are trimmed

    // Method to generate books and randomize their colors
    public void GenerateBooks()
    {
        // Deactivate all book prefabs
        foreach (var book in BookCollections)
        {
            book.SetActive(false);
        }

        // Randomly select one book prefab to activate
        if (BookCollections.Length > 0)
        {
            int randomIndex = Random.Range(0, BookCollections.Length);
            GameObject selectedBook = BookCollections[randomIndex];
            selectedBook.SetActive(true);

            // Randomize the color of all books within the selected book collection
            ApplyRandomColorsToBooks(selectedBook.transform);
        }
    }

    // Method to generate unique books
    public void GenerateUniqueBooks(ref List<int> usedIndices)
    {
        // Deactivate all book prefabs
        foreach (var book in BookCollections)
        {
            book.SetActive(false);
        }

        // Select a unique layout index
        int randomIndex = GetUniqueRandomIndex(BookCollections.Length, ref usedIndices);
        if (randomIndex >= 0)
        {
            GameObject selectedBook = BookCollections[randomIndex];
            selectedBook.SetActive(true);

            // Randomize the color of all books within the selected book collection
            ApplyRandomColorsToBooks(selectedBook.transform);
        }
    }

    // Helper method to get a unique random index
    private int GetUniqueRandomIndex(int length, ref List<int> usedIndices)
    {
        if (usedIndices.Count >= length)
        {
            return -1; // All indices are used
        }

        int randomIndex;
        do
        {
            randomIndex = Random.Range(0, length);
        } while (usedIndices.Contains(randomIndex));

        usedIndices.Add(randomIndex);
        return randomIndex;
    }

    // Apply random colors to all books within the book collection (only direct children)
    private void ApplyRandomColorsToBooks(Transform parent)
    {
        foreach (Transform child in parent)
        {
            if (child.name.Contains("Book")) // Assuming the books have "Book" in their name
            {
                Renderer renderer = child.GetComponent<Renderer>();
                if (renderer != null)
                {
                    if (Trimmed)
                    {
                        renderer.material = TrimmedBookColors[Random.Range(0, TrimmedBookColors.Length)];
                    }
                    else
                    {
                        renderer.material = BookColors[Random.Range(0, BookColors.Length)];
                    }
                }
            }
        }
    }

    // Draw a red sphere gizmo in the editor
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position, 0.2f);
    }
}
