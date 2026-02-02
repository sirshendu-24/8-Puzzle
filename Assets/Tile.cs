using UnityEngine;
using UnityEngine.UI;

public class Tile : MonoBehaviour
{
    private Button button;
    public int value;
    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        SwapTiles.Instance.OnTileClicked(transform);
    }
}
