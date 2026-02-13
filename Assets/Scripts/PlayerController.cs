using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;



public class PlayerController : MonoBehaviour
{
    // Variables related to the movement system
    public InputAction MoveAction;
    Rigidbody2D rigidbody2d;
    Vector2 move;
    public float speed = 5.0f;
    float movementSpeed;

    // Variables related to the health system
    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    public int maxHealth = 5;
    public int health { get { return currentHealth; }}

    int currentHealth;
    Vector3 spawnPoint;

    // Delay healing over time
    public float timeInert = 1.8f;
    bool isInert;
    float healingCooldown;

    // Variables related to temporary invincibility
    public float timeInvincible = 0.01f;
    bool isInvincible;
    float damageCooldown;

    // Player animation variables
    Animator animator;
    Vector2 moveDirection = new Vector2(0,-1);
    
    // Shoot projectile variables
    public GameObject projectilePrefab;
    public InputAction rangedAction;

    // Variables for close ranged attack
    public GameObject WeaponObject;
    public InputAction meleeAction;

    // Variables to give SpeedBoost powerup
    public bool SpeedBoost;
    bool isSpeedBoost;
    public float SpeedBoostDuration = 5.0f;
    public InputAction powerUp;
    SpriteRenderer sprite;

    // Variables for attacked cooldown
    public float attack = 1.0f;
    bool hasAttacked;

    float attackCooldown;



    // Start is called before the first frame update
    void Start()
    {
        MoveAction.Enable();
        rigidbody2d = GetComponent<Rigidbody2D>();
        movementSpeed = speed;
        currentHealth = maxHealth;
        
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        rangedAction.Enable();
        rangedAction.performed += Launch;

        meleeAction.Enable();
        meleeAction.performed += Stab;

        powerUp.Enable();
        powerUp.performed += SugarRush;

        spawnPoint = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHealth)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
        }
        move = MoveAction.ReadValue<Vector2>();
        if (isInvincible)
        {
            damageCooldown -= Time.deltaTime;
            if (damageCooldown < 0)
            {
                isInvincible = false;
                rigidbody2d.velocity = Vector3.zero;
            }
        }
        if (isInert)
        {
            healingCooldown -= Time.deltaTime;
            if (healingCooldown < 0)
            {
                isInert = false;
            }
        }
        if (isSpeedBoost)
        {
            SpeedBoostDuration -= Time.deltaTime;
            if (SpeedBoostDuration < 0)
            {
                isSpeedBoost = false;
                movementSpeed = speed;
                Time.timeScale = 1;
                sprite.color = new Color(1, 1, 1, 1);
            }
        }
        if (hasAttacked)
        {
            attackCooldown -= Time.deltaTime;
            if (attackCooldown < 0)
            {
                hasAttacked = false;
            }
        }
    }

    // Change health of player upon interaction
    public void ChangeHealth (int amount)
    {
        if (amount < 0)
        {
            if (isInvincible)
            {
                return;
            }
            isInvincible = true;
            damageCooldown = timeInvincible;
            StartCoroutine(DamageAgent());
        }
        if (amount > 0)
        {
            if (isInert)
            {
                return;
            }
            isInert = true;
            healingCooldown = timeInert;
        }

        // Set health value, respawn if reached 0 health
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        //MainUIHandler.instance.SetHealthValue(currentHealth / (float)maxHealth);

        // Respawn at start
        if (currentHealth <= 0)
        {
            transform.position = spawnPoint;
            currentHealth = maxHealth;
            rigidbody2d.velocity = Vector3.zero;
        }
    }

    // Update at regular intervals
    void FixedUpdate()
    {
        if (isInvincible)
        {
            return;
        }

        if(!Mathf.Approximately(move.x, 0.0f) || !Mathf.Approximately(move.y,0.0f))
        {
            moveDirection.Set(move.x, move.y);
            moveDirection.Normalize();
        }

        animator.SetFloat("Move X", moveDirection.x);
        animator.SetFloat("Move Y", moveDirection.y);
        animator.SetFloat("Speed", move.magnitude);

        // Move player character
        Vector2 position = (Vector2)rigidbody2d.position + move * movementSpeed * Time.deltaTime;
        rigidbody2d.MovePosition(position);
        
        // point weapon
        WeaponObject.transform.rotation = Quaternion.FromToRotation(transform.up, moveDirection);
        WeaponObject.transform.position = transform.position + (Vector3)moveDirection*3.0f + Vector3.up*1.25f;

    }

    // start drawing the arrow projectile
    void Launch(InputAction.CallbackContext context)
    {
        if (hasAttacked)
        {
            return;
        }
        hasAttacked = true;
        attackCooldown = attack;

        StartCoroutine(DrawBow());   
    }

    // Do melee attack
    void Stab(InputAction.CallbackContext context)
    {
        if (hasAttacked)
        {
            return;
        }
        hasAttacked = true;
        attackCooldown = attack;
        
        StartCoroutine(SwordStab());
    }

    // Trigger Speed Boost
    void SugarRush(InputAction.CallbackContext context)
    {
        if (SpeedBoost)
        {
            isSpeedBoost = true;
            Time.timeScale = 0.4f;
            movementSpeed = 10.0f;
            sprite.color = new Color(1, 1, 0, 1);
        }
    }


    //Result of being hit
    IEnumerator DamageAgent()
    {
        sprite.color = new Color(1, 0, 0, 1);
        WeaponObject.SetActive(false);
        
        yield return new WaitForSeconds(0.25f);
        
        rigidbody2d.velocity = Vector3.zero;
        sprite.color = new Color(1, 1, 1, 1);
    }

    //Shoot the bow
    IEnumerator DrawBow()
    {
        animator.SetTrigger("Ranged");
        
        yield return new WaitForSeconds(0.5f);
        
        // Create and shoot arrow after drawing bow
        GameObject projectileObject = Instantiate(projectilePrefab, rigidbody2d.position + Vector2.up * 1.5f, Quaternion.FromToRotation(transform.up, moveDirection));
        Projectiles projectile = projectileObject.GetComponent<Projectiles>();
        projectile.Launch(moveDirection, 700);
    }

    //Attach with sword
    IEnumerator SwordStab()
    {
        animator.SetTrigger("Melee");

        yield return new WaitForSeconds(0.2f);

        WeaponObject.SetActive(true);
        
        yield return new WaitForSeconds(0.2f);

        WeaponObject.SetActive(false);
    }
}
