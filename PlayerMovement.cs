using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    [Header("Components")]
    public Rigidbody2D rb;
    public Animator anim;
    public Text healthDisplay;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpHeight = 16f;
    private float movement;
    private bool facingRight = true;
    private bool isDead = false;

    [Header("Ground Check System")]
    public Transform groundCheck; // Objek kosong di kaki Player
    public float checkRadius = 0.2f;
    public LayerMask groundLayer; // Pilih Layer "Ground" di Inspector
    private bool isGround;

    [Header("Combat Settings")]
    public Transform attackPoint;
    public float attackRadius = 1f;
    public LayerMask attacklayer;
    public int maxHealth = 100;

    void Update()
    {
        if (isDead) return;

        if (maxHealth <= 0) Die();
        if (healthDisplay != null) healthDisplay.text = maxHealth.ToString();

        isGround = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        
        anim.SetFloat("Run", Mathf.Abs(movement));
        anim.SetBool("isMoving", movement != 0);
        anim.SetBool("Jump", !isGround);
        

        HandleFlip();
    }

    void FixedUpdate()
    {
        if (isDead) return;
        rb.velocity = new Vector2(movement * moveSpeed, rb.velocity.y);
    }

    void HandleFlip()
    {

        if (movement < 0f && facingRight) Flip();
        else if (movement > 0f && !facingRight) Flip();
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    void OnMove(InputValue value)
    {
        if (isDead) return;
        movement = value.Get<Vector2>().x;
    }

    void OnJump()
    {
        if (isGround && !isDead)
        {
            Debug.Log("JUMP BERHASIL");
            rb.velocity = new Vector2(rb.velocity.x, 0);
            rb.AddForce(Vector2.up * jumpHeight, ForceMode2D.Impulse);
        }
        else
        {
            Debug.Log("Gagal Jump: isGround = " + isGround);
        }
    }

    void OnAttack()
    {
        if (isDead) return;
        anim.SetTrigger("Attack");
    }

    public void Attack()
    {
        Collider2D collinfo = Physics2D.OverlapCircle(attackPoint.position, attackRadius, attacklayer);
        if (collinfo)
        {
            PatrolEnemy enemy = collinfo.GetComponent<PatrolEnemy>();
            if (enemy != null) enemy.TakeDamage(1);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        maxHealth -= damage;
    }

    void Die()
    {
        isDead = true;
        anim.SetTrigger("Death");
        rb.velocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;
        
        var gm = FindObjectOfType<GameManajer>();
        if (gm != null) gm.isGameActive = false;
    }

    public void DestroySelf() { Destroy(gameObject); }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
    }
}