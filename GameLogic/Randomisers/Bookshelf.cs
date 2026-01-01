using System.Collections.Generic;
using UnityEngine;

public class Bookshelf : MonoBehaviour
{
    // Method to generate books on all child BookSpawner components with unique layouts
    public void GenerateAllBooks()
    {
        BookSpawner[] spawners = GetComponentsInChildren<BookSpawner>();
        List<int> usedIndices = new List<int>(); // List to track used layout indices

        foreach (BookSpawner spawner in spawners)
        {
            spawner.GenerateUniqueBooks(ref usedIndices);
        }
    }
}
