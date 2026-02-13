using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class Projectiles : MonoBehaviour
{
    Rigidbody2D rigidbody2d;
    float lifeSpan = 1.5f;
    public int damage = 1;


    // Start is called before the first frame update
    void Awake()
    {
    	rigidbody2d = GetComponent<Rigidbody2D>();
    }

    // Delete after travelling certain distance
    void Update()
    {
        lifeSpan -= Time.deltaTime;
        if(lifeSpan < 0.0f)
        {
            Destroy(gameObject);
        }
    }

    // Send the projectile flying
    public void Launch(Vector2 direction, float force)
    {
        rigidbody2d.AddForce(direction * force);

    }

    // Result of hitting enemy
    void OnCollisionEnter2D(Collision2D other)
    {
        EnemyController enemy = other.collider.GetComponent<EnemyController>();
        if (enemy != null)
        {
            enemy.Hit(damage, other);
        }
        Destroy(gameObject);
    }
}
