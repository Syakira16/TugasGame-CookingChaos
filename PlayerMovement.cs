using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public string currentFood = "";
    public int hp = 3;
    public int maxHP = 3;
    private Rigidbody2D rb;
    private Vector2 movement;

    [Header("Game Over")]
    public GameObject gameOverUI;

    private bool isDead = false;

    public GameObject gameOverPanel;
    public DamageFlash damageFlash;
    public SpriteRenderer spriteRenderer;
    private Vector3 handDefaultPos;
    private Animator anim;


    [Header("Food Visual")]
    public SpriteRenderer heldFoodRenderer;

    public Sprite mieSprite;
    public Sprite kopiSprite;
    public Sprite tehSprite;

    void Start()
    {
        hp = maxHP;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        handDefaultPos =
        heldFoodRenderer.transform.localPosition;
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        bool isMoving =
        movement.x != 0 || movement.y != 0;

        anim.SetBool("isWalking", isMoving);

        if (movement.x > 0)
        {
            spriteRenderer.flipX = false;

            Vector3 pos =
                heldFoodRenderer.transform.localPosition;

            pos.x = Mathf.Abs(handDefaultPos.x);

            heldFoodRenderer.transform.localPosition = pos;
        }
        else if (movement.x < 0)
        {
            spriteRenderer.flipX = true;

            Vector3 pos =
                heldFoodRenderer.transform.localPosition;

            pos.x = -Mathf.Abs(handDefaultPos.x);

            heldFoodRenderer.transform.localPosition = pos;
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (!string.IsNullOrEmpty(currentFood))
            {
                Debug.Log("MAKANAN DIBUANG");
                ClearFood();
            }
            else
            {
                Debug.Log("TIDAK ADA MAKANAN");
            }
        }
    }

    void FixedUpdate()
    {
        rb.velocity = movement.normalized * moveSpeed;
    }

    public void TakeDamage()
    {
        if (isDead)
            return;

        hp--;

        Debug.Log("Player kena damage");

        if (hp <= 0)
        {
            Die();
        }

    }

    void Die()
    {
        isDead = true;

        Debug.Log("GAME OVER");
        GameManager.instance.ShowGameOverScore();
        gameOverUI.SetActive(true);

        Time.timeScale = 0f;

        gameOverPanel.SetActive(true);
    }

    public void PickFood(string foodName)
    {
        currentFood = foodName;

        heldFoodRenderer.gameObject.SetActive(true);

        switch (foodName)
        {
            case "MIE":
                heldFoodRenderer.sprite = mieSprite;
                break;

            case "KOPI":
                heldFoodRenderer.sprite = kopiSprite;
                break;

            case "TEH":
                heldFoodRenderer.sprite = tehSprite;
                break;
        }
    }

    public void ClearFood()
    {
        currentFood = "";

        heldFoodRenderer.gameObject.SetActive(false);
        Debug.Log("SPRITE AKTIF");
    }
}
