using UnityEngine;

public class RaycastWeapon : MonoBehaviour
{
    public Transform RayWeapon;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit2D Hit = Physics2D.Raycast(RayWeapon.position, Vector2.right, 10);
        if (Hit.collider.CompareTag("Enemy") && Input.GetKeyDown(KeyCode.S))
        {
            Hit.collider.transform.GetComponent<EnemyHitbox>().EnemyBasic.TakeDamage();
        }
    }
}
