using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EnemyController : MonoBehaviour
{
    // Variables for movement
    public float speed;
    Rigidbody2D rigidbody2d;
    public bool vertical;
    public bool boxMovement;
    private bool alternate = false;
    
    // Variables to change directions
    public float changeTime = 3.0f;
    float timer;
    int direction = 1;

    // Animation
    Animator animator;
    SpriteRenderer sprite;

    // Variables to interect with projectile
    bool aggressive = true;
    public float passiveTime = 0.05f;
    float passiveTimer;

    // Variables related to the health system
    public int maxHealth = 3;
    public int health { get { return currentHealth; }}

    int currentHealth;
    
    // Attack variables
    public bool isRanged;
    private bool inRange = false;
    public float Range = 10.0f;
    public GameObject projectilePrefab; 
    private GameObject Target;
    
    public float boulderThrowTime = 4.0f;
    float throwTimer;
    bool attackThrown;
    
    public int damage = 1;


    // Start is called before the first frame update
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        
        currentHealth = maxHealth;
        timer = changeTime;
        Target = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        // Set movement direction
        timer -= Time.deltaTime;
        
        if (timer < 0)
        {
            direction = -direction;
            timer = changeTime;

            if (boxMovement)
            {
                vertical = !vertical;

                if (alternate)
                {
                    direction = -direction;
                    alternate = false;
                }
                else
                {
                    alternate = true;
                }
            }
        }

        // after being hit
        /*passiveTimer -= Time.deltaTime;

        if (passiveTimer < 0)
        {
            aggressive = true;
            rigidbody2d.velocity = Vector3.zero;

        }*/

        // Find distance to Player
        float distance = (transform.position - Target.transform.position).magnitude;
        if (distance <= Range)
        {
            inRange = true;
        } else {
            inRange = false;
        }

        if (!isRanged)
        {
            return;
        }

        throwTimer -= Time.deltaTime;

        if (throwTimer < 0 && distance <= Range)
        {
            StartCoroutine(RangedAttack());
        }

        if (throwTimer > 0 && distance > Range)
        {
            animator.SetBool("Walking", true);
        }
    }

    // FixedUpdate is called periodically
    void FixedUpdate()
    {
        if(!aggressive || (isRanged && inRange))
        {
            return;
        }

        Vector2 position = rigidbody2d.position;
        Vector2 moveDirection = (Vector2)(Target.transform.position-transform.position).normalized;

        if (!inRange) 
        {
            if (vertical)
            {
                position.y = position.y + speed * direction * Time.deltaTime;
                moveDirection = new Vector2(0, direction);
            }
            else
            {
                position.x = position.x + speed * direction * Time.deltaTime;
                moveDirection = new Vector2(direction, 0);
            }
        } else if (!isRanged && inRange) {
            position = Vector2.MoveTowards(transform.position, Target.transform.position, speed * Time.deltaTime);
            moveDirection = (Vector2)(Target.transform.position-transform.position).normalized;
        }

        animator.SetFloat("Move X", moveDirection.x);
        animator.SetFloat("Move Y", moveDirection.y);

        rigidbody2d.MovePosition(position);
    }

    // Result of hitting Player
    void OnCollisionEnter2D(Collision2D other)
    {
        PlayerController player = other.gameObject.GetComponent<PlayerController>();
        if (player != null)
        {
            Vector2 knockBackDir = (other.transform.position - transform.position).normalized;
            other.gameObject.GetComponent<Rigidbody2D>().AddForce(knockBackDir * 10, ForceMode2D.Impulse);
            player.ChangeHealth(-damage);
        }
    }

    // Result of being hit by attack
    public void Hit(int damage, Collision2D other)
    {
        // Knockback
        aggressive = false;
        passiveTimer = passiveTime;

        Vector2 knockBackDir = other.contacts[0].point - (Vector2)transform.position;
        knockBackDir = -knockBackDir.normalized;
        other.gameObject.GetComponent<Rigidbody2D>().AddForce(knockBackDir*10, ForceMode2D.Impulse);

        // Damage
        currentHealth = currentHealth - damage;
        StartCoroutine(DamageAgent());
    }
    
    IEnumerator DamageAgent()
    {
        if (currentHealth <= 0)
        {
            rigidbody2d.simulated = false;
            animator.SetTrigger("Die");
            yield return new WaitForSeconds(0.5f);
            Destroy(gameObject);
        }
        else
        {
            sprite.color = new Color(1, 0, 0, 1);
            aggressive = false;

            yield return new WaitForSeconds(0.25f);

            rigidbody2d.velocity = Vector3.zero;
            aggressive = true;
            sprite.color = new Color(1, 1, 1, 1);
        }
    }

    IEnumerator RangedAttack()
    {
        // Calculate direction of attack
        throwTimer = boulderThrowTime;
        Vector2 throwDirection = (Vector2)(Target.transform.position-transform.position).normalized;
        animator.SetBool("Walking", false);

        //look at direction
        animator.SetFloat("Move X", throwDirection.x);
        animator.SetFloat("Move Y", throwDirection.y);


        yield return new WaitForSeconds(0.1f);


        // throw attack
        GameObject projectileObject = Instantiate(projectilePrefab, rigidbody2d.position + throwDirection * 1.5f, Quaternion.FromToRotation(transform.up, throwDirection));
        EnemyProjectiles projectile = projectileObject.GetComponent<EnemyProjectiles>();
        projectile.Launch(throwDirection, 450);
    }
}
