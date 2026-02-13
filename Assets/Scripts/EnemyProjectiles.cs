using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class EnemyProjectiles : MonoBehaviour
{
    Rigidbody2D rigidbody2d;
    float lifeSpan = 2.0f;
    public int damage = 3;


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

    // Result of hitting Player
    void OnCollisionEnter2D(Collision2D other)
    {        
        PlayerController player = other.collider.GetComponent<PlayerController>();
        if (player != null)
        {
            player.ChangeHealth(-damage);

            Vector2 knockBackDir = (Vector2)transform.position - other.contacts[0].point;
            knockBackDir = -knockBackDir.normalized;
            other.gameObject.GetComponent<Rigidbody2D>().AddForce(knockBackDir*10, ForceMode2D.Impulse);
        }
        Destroy(gameObject);
    }
}
