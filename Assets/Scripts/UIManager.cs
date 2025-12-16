using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public Sprite filledStar;

    public Image[] stars;

    private int index = 0;

    // Start is called before the first frame update
    private void Awake()
    {
        Instance = this;
    }

    // Update is called once per frame
    public void UpdateStars()
    {
        stars[index++].sprite = filledStar;
    }
}
