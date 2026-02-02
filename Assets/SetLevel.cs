using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SetLevel : MonoBehaviour
{

    [SerializeField] private int gameLevel = 0;
    Button btn;
    void Start()
    {
        btn=GetComponent<Button>();
        btn.onClick.AddListener(OnButtonPressed);
    }

    

    void OnButtonPressed()
    {
        gameManager.instance.level = gameLevel;
        gameManager.instance.LoadGameScene();
    }
    
}
