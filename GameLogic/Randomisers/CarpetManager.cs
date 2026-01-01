using UnityEngine;

public class CarpetManager : MonoBehaviour
{
    public GameObject cornerPrefab;
    public GameObject edgePrefab;
    public GameObject fillerPrefab;
    
    [SerializeField] private int width = 2;
    [SerializeField] private int height = 2;
    
    private const float TILE_SIZE = 2f;
    
    public void ResizeCarpet(int newWidth, int newHeight)
    {
        width = Mathf.Max(2, newWidth);
        height = Mathf.Max(2, newHeight);
        GenerateCarpet();
    }
    
    public void GenerateCarpet()
    {
        // Store current position and rotation
        Vector3 carpetCenter = transform.position;
        Quaternion carpetRotation = transform.rotation;
        
        // Destroy existing tiles
        DestroyExistingTiles();

        // Calculate the offset to keep the carpet centered
        float offsetX = (width - 1) * TILE_SIZE * 0.5f;
        float offsetZ = (height - 1) * TILE_SIZE * 0.5f;

        for (int z = 0; z < height; z++)
        {
            for (int x = 0; x < width; x++)
            {
                GameObject tilePrefab;
                Quaternion tileRotation;

                // Determine tile type
                if (IsCorner(x, z))
                {
                    tilePrefab = cornerPrefab;
                }
                else if (IsEdge(x, z))
                {
                    tilePrefab = edgePrefab;
                }
                else
                {
                    tilePrefab = fillerPrefab;
                }

                // Determine rotation
                if (x == 0) // First column
                {
                    tileRotation = (z == height - 1) ? Quaternion.Euler(0, 180, 0) : Quaternion.Euler(0, 90, 0);
                }
                else if (x == width - 1) // Last column
                {
                    tileRotation = (z == 0) ? Quaternion.Euler(0, 0, 0) : Quaternion.Euler(0, -90, 0);
                }
                else // Middle columns
                {
                    tileRotation = (z == height - 1) ? Quaternion.Euler(0, 180, 0) : Quaternion.Euler(0, 0, 0);
                }

                // Calculate position relative to the carpet's center
                Vector3 localPosition = new Vector3(x * TILE_SIZE - offsetX, 0, z * TILE_SIZE - offsetZ);
                
                // Apply carpet's rotation to the local position
                Vector3 rotatedPosition = carpetRotation * localPosition;
                Vector3 worldPosition = carpetCenter + rotatedPosition;

                // Combine carpet rotation with tile rotation
                Quaternion finalRotation = carpetRotation * tileRotation;

                GameObject tile = Instantiate(tilePrefab, worldPosition, finalRotation, transform);
                tile.name = $"Tile_{x}_{z}";
            }
        }

        // Ensure the carpet's transform matches the stored values
        transform.position = carpetCenter;
        transform.rotation = carpetRotation;
    }
    
    private void DestroyExistingTiles()
    {
        while (transform.childCount > 0)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }
    }

    private bool IsCorner(int x, int z)
    {
        return (x == 0 || x == width - 1) && (z == 0 || z == height - 1);
    }

    private bool IsEdge(int x, int z)
    {
        return x == 0 || x == width - 1 || z == 0 || z == height - 1;
    }
}