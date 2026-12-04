using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class KeyScript : MonoBehaviour
{
    public GameObject Door;
    public float XMove;
    public float YMove;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            Door.transform.position = new Vector3(Door.transform.position.x + XMove, Door.transform.position.y + YMove, Door.transform.position.z);
            Destroy(this.gameObject);
        }
    }
}
