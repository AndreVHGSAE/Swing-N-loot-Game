using UnityEngine;

public class RaycastWeapon : MonoBehaviour
{
    public Transform RayWeapon;
    public float distance = 5;
    public LayerMask EnemyLayer;
    public float CooldownTimer = 0;

    void Update()
    {
        if (CooldownTimer >= 0)
            CooldownTimer -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.S) && CooldownTimer <= 0)
        {
            RaycastHit2D Hit = Physics2D.Raycast(RayWeapon.position, Vector2.right, distance, EnemyLayer);
            if (Hit.collider.TryGetComponent(out EnemyHitbox Enemy))
            {
                Enemy.EnemyBasic.TakeDamage();
                CooldownTimer = 5;
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(RayWeapon.position, (Vector2)(RayWeapon.position)+Vector2.right * distance);
    }
}
