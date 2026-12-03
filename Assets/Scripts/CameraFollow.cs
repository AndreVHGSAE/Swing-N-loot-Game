using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;
    public float Xoffset = 1.1f;
    public float Yoffset = 1.1f;
    public float XPosOffset = 0;
    public float YPosOffset = 0;

    void Update()
    {
        transform.position = new Vector3((player.transform.position.x/Xoffset)+XPosOffset, (player.transform.position.y/Yoffset)+YPosOffset, transform.position.z);
    }
}

