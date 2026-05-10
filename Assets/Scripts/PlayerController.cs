using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private float horizontalInput;

    [Header("Interaction Settings")]
    public float interactionRange = 1.5f;
    public LayerMask interactionLayer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!GameManager.Instance.gameActive) return;

        horizontalInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    void FixedUpdate()
    {
        if (!GameManager.Instance.gameActive)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    void TryInteract()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactionRange);

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Fireplace"))
            {
                GameManager.Instance.AddFuel();
                GameManager.Instance.StokeFire();
                return;
            }
            if (hit.CompareTag("Fridge"))
            {
                GameManager.Instance.EatFood();
                return;
            }
            if (hit.CompareTag("Generator"))
            {
                GameManager.Instance.ChargeBattery();
                return;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}