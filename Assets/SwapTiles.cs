using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class SwapTiles : MonoBehaviour
{
    public static SwapTiles Instance;

    private Transform blankTile;
    [SerializeField] private TileSpawner tileSpawner;
    [SerializeField] private Transform gridParent;
    public int moves = 0;
    [SerializeField] private GameObject levelComplete;
    [SerializeField] private GameObject gameON;
    [SerializeField] private TextMeshProUGUI movesCount;
   [SerializeField] private StarCalculate starCalculate;
    private void Awake()
    {
        Instance = this;
    }

    public void OnTileClicked(Transform clickedTile)
    {
        if (IsAdjacent(clickedTile, blankTile))
        {
            SwapTilesMethod(clickedTile, blankTile);
            moves++;
            movesCount.text = "MOVES : " + moves.ToString();
            if (IsPuzzleSolved())
            {
                starCalculate.ShowStar(moves,gameManager.instance.level);
               
                
                levelComplete.SetActive(true);
                gameON.SetActive(false);
            }
            

        }
    }
    public void SetBlankTile(Transform blank)
    {
        blankTile = blank;
    }

    void SwapTilesMethod(Transform tileA, Transform tileB)
    {
        int indexA = tileA.GetSiblingIndex();
        int indexB = tileB.GetSiblingIndex();

        tileA.SetSiblingIndex(indexB);
        tileB.SetSiblingIndex(indexA);
    }

    bool IsAdjacent(Transform a, Transform b)
    {
        int indexA = a.GetSiblingIndex();
        int indexB = b.GetSiblingIndex();

        int size = tileSpawner.currentLevel;

        int ax = indexA % size;
        int ay = indexA / size;

        int bx = indexB % size;
        int by = indexB / size;

        return Mathf.Abs(ax - bx) + Mathf.Abs(ay - by) == 1;
    }

    bool IsPuzzleSolved()
    {
        int childCount = gridParent.childCount;

        for (int i = 0; i < childCount - 1; i++)
        {
            Tile tile = gridParent.GetChild(i).GetComponent<Tile>();

            if (tile.value != i + 1)
                return false;
        }
        Tile lastTile = gridParent.GetChild(childCount - 1).GetComponent<Tile>();
        return lastTile.value == 0;
    }
}
