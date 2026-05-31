using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public enum CustomerState
{
    Waiting,
    Angry,
    Chasing,
    Attack
}

public class CustomerOrder : MonoBehaviour
{

    public string currentOrder;

    //public TextMeshProUGUI orderText;
    public Image orderImage;
    public float attackDistance = 0.5f;

    private bool playerInside = false;
    private PlayerMovement targetPlayer;
    private PlayerMovement player;
    private SpriteRenderer sr;
    public LayerMask wallLayer;

    public float wallCheckDistance = 0.1f;

    [Header("Timer")]
    public float waitTime = 15f;
    public float currentTime;
    private bool isAngry = false;

    [Header("FSM")]
    public CustomerState currentState;

    [Header("Chase AI")]
    public float chaseSpeed = 4f;
    public float chaseDuration = 5f;
    private float chaseTimer;

    [HideInInspector]
    public Transform myPoint;

    [HideInInspector]
    public CustomerSpawner spawner;

    private DamageFlash damageFlash;
    public GameObject moneyPopupPrefab;

    private string[] foodList =
    {
        "MIE",
        "KOPI",
        "TEH"
    };

    [Header("Order Sprites")]
    public Sprite mieSprite;
    public Sprite kopiSprite;
    public Sprite tehSprite;

    void Start()
    {
        currentTime = waitTime;
        currentState = CustomerState.Waiting;
        sr = GetComponent<SpriteRenderer>();
        targetPlayer = FindObjectOfType<PlayerMovement>();

        player = FindObjectOfType<PlayerMovement>();
        currentState = CustomerState.Waiting;
        damageFlash = FindObjectOfType<DamageFlash>();
        GenerateOrder();
    }

    void Update()
    {
        currentTime -= Time.deltaTime;

        if (currentTime <= 0 && !isAngry)
        {
            BecomeAngry();
        }

        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            TryServeFood();
        }

        if (currentState == CustomerState.Chasing)
        {
            chaseTimer -= Time.deltaTime;

            ChasePlayer();

            if (chaseTimer <= 0)
            {
                LeaveCustomer();
            }
        }
        if (currentTime <= 2f)
        {
            sr.color =
                Color.Lerp(
                    Color.white,
                    Color.red,
                    Mathf.PingPong(Time.time * 5, 1)
                );
        }
    }

    void GenerateOrder()
    {
        int randomIndex = Random.Range(0, foodList.Length);

        currentOrder = foodList[randomIndex];

        Debug.Log("Order Dipilih: " + currentOrder);

        switch (currentOrder)
        {
            case "MIE":
                orderImage.sprite = mieSprite;
                break;

            case "KOPI":
                orderImage.sprite = kopiSprite;
                break;

            case "TEH":
                orderImage.sprite = tehSprite;
                break;
        }
        //Debug.Log(currentOrder);
        //orderText.text = currentOrder;

    }

    void TryServeFood()
    {
        if (currentState != CustomerState.Waiting) return;

        if (player.currentFood == currentOrder)
        {
            Debug.Log("Pesanan BENAR");
            GameManager.instance.AddMoney(10);
            player.currentFood = "";
            spawner.FreePoint(myPoint);
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("Pesanan SALAH");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside = true;

            player = collision.GetComponent<PlayerMovement>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside = false;
        }
    }

    void BecomeAngry()
    {
        isAngry = true;
        currentState = CustomerState.Angry;
        sr.color = Color.red;

        Debug.Log("Customer MARAH");

        Invoke(nameof(StartChasing), 3f);
    }

    void StartChasing()
    {
        currentState = CustomerState.Chasing;

        sr.color = Color.magenta;

        damageFlash.ShowFlash();

        chaseTimer = chaseDuration;

        Debug.Log("Customer CHASE");
    }

    //void StartAttack()
    //{
    //    if (currentState == CustomerState.Attack)
    //        return;
    //    currentState = CustomerState.Attack;
    //    sr.color = Color.black;

    //    targetPlayer.TakeDamage();
    //    Destroy(gameObject);

    //    Debug.Log("Customer ATTACK");
    //}

    void ChasePlayer()
    {
        
        if (targetPlayer == null)
            return;

        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPlayer.transform.position,
            chaseSpeed * Time.deltaTime
        );

        float distance = Vector2.Distance(
            transform.position,
            targetPlayer.transform.position
        );

        if (distance < attackDistance)
        {
            AttackPlayer();
        }
       
    }

    void AttackPlayer()
    {
        if (currentState == CustomerState.Attack)
            return;

        currentState = CustomerState.Attack;

        damageFlash.HideFlash();

        player.TakeDamage();

        spawner.FreePoint(myPoint);

        Destroy(gameObject);
        Debug.Log("Customer ATTACK");
    }

    void LeaveCustomer()
    {
        damageFlash.HideFlash();

        spawner.FreePoint(myPoint);

        Destroy(gameObject);
    }

    public void ReceiveFood(string food)
    {
        if (currentState != CustomerState.Waiting)
            return;

        if (food == currentOrder)
        {
            Debug.Log("Pesanan benar");

            GameManager.instance.AddMoney(10);
            ShowMoneyPopup(10);
            LeaveCustomer();
        }
        else
        {
            Debug.Log("Pesanan salah");
        }
    }

    void ShowMoneyPopup(int amount)
    {
        GameObject popup = Instantiate(
            moneyPopupPrefab,
            transform.position + Vector3.up,
            Quaternion.identity
        );

        popup.GetComponent<MoneyPopUp>()
            .Setup(amount);
    }
}
