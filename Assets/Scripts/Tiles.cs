using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

// This class manages the behavior of individual tiles in the game, including their appearance and merging logic
public class Tiles : MonoBehaviour
{
    [SerializeField] private TileTypes[] tileTypes; // All possible tiles in the game
    [SerializeField] private TextMeshProUGUI numberText; // Text on the tile
    [SerializeField] private Image backgroundColor; // The tile's background color

    public int typeIndex { get; private set; }

    public int number => tileTypes[typeIndex].number;

    // Remember which cell the tile is currently in
    public Cells cell { get; private set; }
    public void SetCell(Cells newCell)
    {
        cell = newCell;
    }

    // Update the tile based on its index
    public void SetState(int index)
    {
        if (index < 0 || index >= tileTypes.Length)
            return;

        typeIndex = index;
        TileTypes tileType = tileTypes[index];
        numberText.text = tileType.number.ToString();
        backgroundColor.color = tileType.backgroundColor;
        numberText.color = tileType.textColor;
    }

    // Animate the tiles
    public IEnumerator AnimateMove(Vector3 targetPosition)
    {
        float duration = 0.1f;
        float elapsed = 0f;

        Vector3 startPosition = transform.position;

        while (elapsed < duration)
        {
            if (this == null)
                yield break;

            transform.position = Vector3.Lerp(startPosition, targetPosition, elapsed / duration);

            elapsed += Time.deltaTime;
            yield return null;
        }
        if (this != null)
            transform.position = targetPosition;
    }

    public IEnumerator DestroyAfterAnimation(Tiles tile)
    {
        yield return new WaitForSeconds(0.12f);

        if (tile != null)
            Destroy(tile.gameObject);
    }

    // Merge the tiles

    public bool mergedThisTurn;
    public void Merge()
    {
        if (typeIndex < tileTypes.Length - 1) // Prevents array out of bounds error
        {
            SetState(typeIndex + 1);
        }
    }
}
