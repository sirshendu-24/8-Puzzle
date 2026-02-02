using UnityEngine;

public class UIinteraction : MonoBehaviour
{


    [SerializeField] private GameObject levelPannel;
    public void OnPlayButoonPressed()
    {
        levelPannel.SetActive(true);
    }
}
