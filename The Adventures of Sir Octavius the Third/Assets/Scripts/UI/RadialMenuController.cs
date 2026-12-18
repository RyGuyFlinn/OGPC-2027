using UnityEngine;

public class RadialMenuController : MonoBehaviour
{
    public GameObject radialMenu;
    public RadialItem[] radialItems;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            radialMenu.SetActive(!radialMenu.activeSelf);
        }

        if (radialMenu.activeSelf)
        {
            Time.timeScale = 0.25f;
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
        }
        else
        {
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
        }
    }
    
    public void SetColorActive(Color _color)
    {
        Debug.Log("Call set Color Active");
        foreach(RadialItem item in radialItems)
        {
            if (item.color == _color)
            {
                item.active = true;
                Debug.Log("Activate Color");
            }
        }
    }
}
