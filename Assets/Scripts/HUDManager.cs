//unity references
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class HUDManager : MonoBehaviour
{
    //references the hearts on your hud. one heart disappears upon each death.
    [Header("Lives UI")]
    public GameObject heart1;
    public GameObject heart2;
    public GameObject heart3;

    //i was really proud of this functionality
    //when you collect a key that key will show up in your hud with a spinning animation
    //if you collect the red key first it will show a red key
    //if you collect a blue key first it will show a blue key etc
    [Header("Keys UI")]
    public GameObject keyRedUI;
    public GameObject keyBlueUI;
    public GameObject keyYellowUI;
    public GameObject keyGreenUI;

    //updates hearts visual to show how many lives are left
    public void UpdateLives(int currentLives) {
        heart1.SetActive(currentLives >= 1);
        heart2.SetActive(currentLives >= 2);
        heart3.SetActive(currentLives >= 3);
    }

    //make key in hud visible when you get that specific key
    public void ShowKey(string keyColor) {
        switch (keyColor)
        {
            case "red":
                keyRedUI.SetActive(true);
                break;
            case "blue":
                keyBlueUI.SetActive(true);
                break;
            case "yellow":
                keyYellowUI.SetActive(true);
                break;
            case "green":
                keyGreenUI.SetActive(true);
                break;
        }
    }
}
