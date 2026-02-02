using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TileSpawner : MonoBehaviour
{

    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private Transform gridPannel;
    [SerializeField] private GridLayoutGroup gridLayoutGroup;
    private float tileHeight;

    public int currentLevel=3;
    Color[] tileColors = new Color[]
{
    new Color32(220,20,60,255),   
    new Color32(255,99,71,255),    
    new Color32(255,127,80,255),   
    new Color32(255,165,0,255),    
    new Color32(255,191,0,255),    
    new Color32(255,215,0,255),    

    new Color32(80,200,120,255),   
    new Color32(46,139,87,255),    
    new Color32(64,224,208,255),   
    new Color32(0,128,128,255),    
    new Color32(135,206,235,255),  
    new Color32(30,144,255,255),   

    new Color32(255,0,255,255),    
    new Color32(255,20,147,255),   
    new Color32(255,105,180,255),  
    new Color32(143,0,255,255),    
    new Color32(128,0,128,255),    
    new Color32(75,0,130,255),     

    new Color32(210,105,30,255),   
    new Color32(160,82,45,255),    
    new Color32(128,128,0,255),    
    new Color32(112,128,144,255),  
    new Color32(70,130,180,255),   
    new Color32(152,255,152,255)   ,
    new Color32(152,255,152,255)
};

    private void Awake()
    {
        if (gameManager.instance != null)
        {
            currentLevel = gameManager.instance.level;
        }
        
    }

    void Start()
    {
        

        tileHeight = gridPannel.GetComponent<RectTransform>().rect.height / currentLevel;
        
        gridLayoutGroup.cellSize =new Vector2( tileHeight,tileHeight);

        SpwanTiles(currentLevel);

    }



    void SpwanTiles(int number) 
    {
        List<int> numbers = new List<int>();

        for (int i = 1; i < number * number; i++)
        {
            numbers.Add(i);
        }

        ShuffleNumbers(numbers);



        for (int i = 0; i < numbers.Count+1; i++) {
            if (i == numbers.Count)
            {
                var tile = Instantiate(tilePrefab, gridPannel);
                tile.GetComponentInChildren<TextMeshProUGUI>().text = "";
                tile.GetComponentInChildren<Image>().color = new Color32(0, 0, 0, 0);
                tile.name ="Blank";
                tile.GetComponent<Tile>().value = 0;
                SwapTiles.Instance.SetBlankTile(tile.transform);
            }
            else
            {
                var tile = Instantiate(tilePrefab, gridPannel);
                tile.GetComponentInChildren<TextMeshProUGUI>().text = numbers[i].ToString();
                tile.GetComponentInChildren<Image>().color = tileColors[numbers[i]];
                tile.name = $"Tile {i}";
                tile.GetComponent<Tile>().value = numbers[i];
            }   
        }

        
    }
    void ShuffleNumbers(List<int> numbers)
    {
        do
        {
            for (int i = 0; i < numbers.Count; i++)
            {
                int rand = Random.Range(i, numbers.Count);
                (numbers[i], numbers[rand]) = (numbers[rand], numbers[i]);
            }

        } while (!IsSolvable(numbers));
    }

    bool IsSolvable(List<int> nums)
    {
        int inversions = 0;

        for (int i = 0; i < nums.Count; i++)
        {
            for (int j = i + 1; j < nums.Count; j++)
            {
                if (nums[i] != 0 && nums[j] != 0 && nums[i] > nums[j])
                    inversions++;
            }
        }

        return inversions % 2 == 0;
    }



    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void Home()
    {
        SceneManager.LoadScene(0);
    }

    public void NextLevel()
    {
        if (currentLevel < 5)
        {
            gameManager.instance.level = currentLevel + 1;
        }
        RestartLevel();
    }


}


