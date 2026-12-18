using UnityEngine;
using UnityEngine.UI;

public class RadialItem : MonoBehaviour
{
    Image img;
    
    public bool active = false;

    public Color notActiveColor;

    public Color color;

    public GameObject[] playerParts;

    void Start()
    {
        img=GetComponent<Image>();
        img.alphaHitTestMinimumThreshold=0.5f;
    }

    void Update()
    {
        if (active == false)
            GetComponent<Image>().color = notActiveColor;
        else if (active == true)
            GetComponent<Image>().color = color;
    }

    public void OnButtonPressed()
    {
        if (active)
        {
            Debug.Log("Color Changed" + color.ToString());
            foreach (GameObject part in playerParts)
            {
                part.GetComponent<SpriteRenderer>().color = color;
            }

            GameObject.Find("RadialMenu").SetActive(false);
        }
    }
}
