using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class StarCalculate : MonoBehaviour
{
  
    [SerializeField] private Image star1;
    [SerializeField] private Image star2;
    [SerializeField] private Image star3;

    public void ShowStar(int moves,int level)
    {
        if (moves <= (50 * (level - 2)))
        {
            star1.GetComponent<Image>().enabled = true;
            star2.GetComponent<Image>().enabled = true;
            star3.GetComponent<Image>().enabled = true;

        }
        else if (moves <= (100 * (level - 2)))
        {
            star1.GetComponent<Image>().enabled = true;
            star2.GetComponent<Image>().enabled = true;
            star3.GetComponent<Image>().enabled = false;
        }
        else {
            star1.GetComponent<Image>().enabled = true;
            star2.GetComponent<Image>().enabled = false;
            star3.GetComponent<Image>().enabled = false;
        }
    }



}
