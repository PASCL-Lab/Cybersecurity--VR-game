using UnityEngine;

public class AutoWallBuilder : MonoBehaviour
{
    public GameObject floor;

    public GameObject wallNorth;
    public GameObject wallSouth;
    public GameObject wallEast;
    public GameObject wallWest;

    public float wallThickness = 0.2f;
    public float wallHeight = 3f;

    [ContextMenu("Build Walls")]
    public void BuildWalls()
    {
        if (floor == null || wallNorth == null || wallSouth == null || wallEast == null || wallWest == null)
        {
            Debug.LogWarning("Please assign all wall and floor GameObjects.");
            return;
        }

        Renderer floorRenderer = floor.GetComponent<Renderer>();
        if (floorRenderer == null)
        {
            Debug.LogWarning("Floor is missing a Renderer component.");
            return;
        }

        Vector3 floorSize = floorRenderer.bounds.size;
        Vector3 floorCenter = floorRenderer.bounds.center;

        // North Wall (top side)
        wallNorth.transform.localScale = new Vector3(floorSize.x, wallHeight, wallThickness);
        wallNorth.transform.position = new Vector3(floorCenter.x, wallHeight / 2f, floorCenter.z + floorSize.z / 2f);

        // South Wall (bottom side)
        wallSouth.transform.localScale = new Vector3(floorSize.x, wallHeight, wallThickness);
        wallSouth.transform.position = new Vector3(floorCenter.x, wallHeight / 2f, floorCenter.z - floorSize.z / 2f);

        // East Wall (right side)
        wallEast.transform.localScale = new Vector3(wallThickness, wallHeight, floorSize.z);
        wallEast.transform.position = new Vector3(floorCenter.x + floorSize.x / 2f, wallHeight / 2f, floorCenter.z);

        // West Wall (left side)
        wallWest.transform.localScale = new Vector3(wallThickness, wallHeight, floorSize.z);
        wallWest.transform.position = new Vector3(floorCenter.x - floorSize.x / 2f, wallHeight / 2f, floorCenter.z);

        Debug.Log("Walls aligned around floor successfully.");
    }
}
