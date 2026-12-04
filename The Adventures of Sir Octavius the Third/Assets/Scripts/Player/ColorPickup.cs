using UnityEngine;

public class ColorPickup : MonoBehaviour
{
    public Color itemColor;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("Color Pick up: " + itemColor.ToString());
            Destroy(this.gameObject);
        }
    }
}
