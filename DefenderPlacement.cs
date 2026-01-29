using UnityEngine;
using System.Collections.Generic;

public class DefenderPlacement : MonoBehaviour
{
    public GameObject[] defenderPrefabs; // Assign 3 defender prefabs in the Inspector
    private GameObject defenderPreview; // Preview defender before placement
    private int selectedDefenderIndex = -1; // -1 means no defender selected
    private HashSet<Vector2> validGridPositions = new HashSet<Vector2>(); // Store valid positions
    private HashSet<Vector2> occupiedSlots = new HashSet<Vector2>(); // Track occupied grid slots
    private Vector2 previewOffset; // Adjusts position based on defender size
    private Dictionary<int, Vector2> placementOffsets = new Dictionary<int, Vector2>(); // Store offsets per defender

    public List<GameObject> placedDefenders = new List<GameObject>(); // List to store placed defenders


   void Start()
    {
        // Find all GridSlots under DefenderGrid and store their positions
        GameObject defenderGrid = GameObject.Find("DefenderGrid");
        if (defenderGrid != null)
        {
            foreach (Transform slot in defenderGrid.transform)
            {
                Vector2 slotPosition = new Vector2(slot.position.x, slot.position.y);
                validGridPositions.Add(slotPosition); // Store valid placement positions
            }
        }
        else
        {
            Debug.LogError("DefenderGrid not found! Make sure it's named correctly in the hierarchy.");
        }
    }
    void Update()
    {
        // Prevent placement if the game has started
        if (StartRoundButton.gameStarted) return;
        
        if (defenderPreview != null)
        {
            // Make the preview follow the mouse cursor
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            defenderPreview.transform.position = mousePosition + previewOffset;

            // Place the defender when left-clicking
            if (Input.GetMouseButtonDown(0))
            {
                TryPlaceDefender(mousePosition);
            }
        }
    }

    public void SelectDefender(int defenderIndex)
    {
        if (StartRoundButton.gameStarted) return;

        if (defenderPreview != null)
        {
            Destroy(defenderPreview);
        }

        selectedDefenderIndex = defenderIndex;
        defenderPreview = Instantiate(defenderPrefabs[selectedDefenderIndex]);

        // Disable colliders so they don't interfere with placement
        defenderPreview.GetComponent<Collider2D>().enabled = false;

        // Calculate offset to align bottom of sprite with mouse cursor
        CalculatePreviewOffset(defenderPreview, selectedDefenderIndex);
    }
    private void CalculatePreviewOffset(GameObject defender, int defenderIndex)
     {
    // Remove manual offsets since the pivot is already set correctly in Unity
    previewOffset = Vector2.zero;
    placementOffsets[defenderIndex] = Vector2.zero;
}   
    void TryPlaceDefender(Vector2 position)
    {
        Vector2 closestSlot = GetClosestGridSlot(position);
        if (closestSlot != Vector2.zero)
        {
            if (!occupiedSlots.Contains(closestSlot)) // Check if slot is occupied
            {
                PlaceDefender(closestSlot);
                occupiedSlots.Add(closestSlot); // Mark slot as occupied
            }
            else
            {
                Debug.Log("This grid slot is already occupied! Choose another slot.");
            }
        }
        else
        {
            Debug.Log("Invalid placement! You must place the defender on a grid slot.");
        }
    }

   void PlaceDefender(Vector2 position)
{
    if (selectedDefenderIndex != -1)
    {
        Vector2 finalPosition = position;
        
        // Apply offset correction based on defender type
        if (placementOffsets.ContainsKey(selectedDefenderIndex))
        {
            finalPosition += placementOffsets[selectedDefenderIndex];
        }

        GameObject placedDefender = Instantiate(defenderPrefabs[selectedDefenderIndex], finalPosition, Quaternion.identity);
        placedDefender.GetComponent<Collider2D>().enabled = true; // Enable collider after placement

        placedDefenders.Add(placedDefender); // Store placed defender

        Destroy(defenderPreview); // Remove preview
        defenderPreview = null;
        selectedDefenderIndex = -1; // Reset selection
    }
}


    private Vector2 GetClosestGridSlot(Vector2 position)
    {
        foreach (Vector2 gridPos in validGridPositions)
        {
            if (Vector2.Distance(gridPos, position) < 0.5f) // Allow small tolerance
            {
                return gridPos; // Return valid grid position
            }
        }
        return Vector2.zero; // No valid position found
    }
}
