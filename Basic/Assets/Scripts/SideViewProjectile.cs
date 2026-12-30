using UnityEngine;

public class SideViewProjectile : MonoBehaviour
{
    public float speed = 11f;
    public float damage = 25f;
    public float maxLifetime = 3f;
    private float direction = 1f;
    private float timer = 0f;

    public void Initialize(float dir)
    {
        direction = Mathf.Sign(dir);
        transform.localScale = new Vector3(direction, 1f, 1f);
    }

    private void Update()
    {
        transform.Translate(Vector3.right * (direction * speed * Time.deltaTime), Space.World);
        timer += Time.deltaTime;
        if (timer >= maxLifetime)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        SideViewDummyEnemy enemy = other.GetComponent<SideViewDummyEnemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
