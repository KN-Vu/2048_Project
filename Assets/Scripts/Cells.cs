using UnityEngine;

public class Cells : MonoBehaviour
{
    [SerializeField] private Vector2Int coordinates;
    public Vector2Int cellCoords => coordinates;
    public Tiles tile { get; private set; }
    public bool isOccupied => tile != null;

    public void SetTile(Tiles newTile)
    {
        tile = newTile;

        if (newTile != null)
        {
            newTile.SetCell(this);
        }
    }
    public void ClearTile()
    {
        tile = null;
    }
    
}
