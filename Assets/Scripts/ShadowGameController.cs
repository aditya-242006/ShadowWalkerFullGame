using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ShadowGameController : MonoBehaviour
{
    [Header("Objects")]
    public Transform lightSource; 
    public GameObject winTextObject;
    public Slider healthBar;
    public Renderer playerRenderer;

    [Header("Settings")]
    public float moveSpeed = 8f;
    public float maxHealth = 100f;
    public float damageRate = 30f;
    public float healRate = 10f;

    [Header("Layers")]
    public LayerMask wallMask;

    private float currentHealth;
    private bool gameEnded = false;

    private Rigidbody rb;
    private Animator anim;

    // --- NEW INTERNAL SETTINGS (Adjust these in code if needed) ---
    private float checkHeight = 1.5f; // Matches your character height

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = maxHealth;
        }

        if (winTextObject != null)
            winTextObject.SetActive(false);
    }

    private void Update()
    {
        if (gameEnded) return;
        CheckShadows();
    }

    private void FixedUpdate()
    {
        if (gameEnded) return;
        MovePlayer();
    }

    // ---------------- LIGHT / SHADOW CHECK (REFINED) ----------------
    private void CheckShadows()
    {
        if (lightSource == null || playerRenderer == null || healthBar == null)
            return;

        // We check 3 points: Feet, Center, and Head
        Vector3[] bodyPoints = new Vector3[] {
            transform.position + Vector3.up * 0.1f,                // Feet
            transform.position + Vector3.up * (checkHeight / 2),   // Center
            transform.position + Vector3.up * checkHeight          // Head
        };

        bool isBeingTouchedByLight = false;

        foreach (Vector3 point in bodyPoints)
        {
            Vector3 toLight = lightSource.position - point;
            float distToLight = toLight.magnitude;
            Vector3 dirToLight = toLight.normalized;

            // Check if light is blocked by a wall for THIS specific point
            bool blockedByWall = Physics.Raycast(point, dirToLight, distToLight, wallMask, QueryTriggerInteraction.Ignore);

            if (!blockedByWall) 
            {
                isBeingTouchedByLight = true;
                break; // If any part is touched, we stop checking and apply damage
            }
        }

        if (isBeingTouchedByLight)
        {
            currentHealth -= damageRate * Time.deltaTime;
            playerRenderer.material.color = Color.red;
        }
        else
        {
            currentHealth += healRate * Time.deltaTime;
            playerRenderer.material.color = Color.blue;
        }

        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        healthBar.value = currentHealth;

        if (currentHealth <= 0f)
        {
            // Reset cursor for the reload
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    // ---------------- MOVEMENT + ANIMATION (UNCHANGED) ----------------
    private void MovePlayer()
    {
        if (rb == null) return;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        bool isMovingInput = (x != 0f || z != 0f);
        bool shiftHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        Vector3 moveDir;
        if (shiftHeld)
        {
            moveDir = isMovingInput ? (transform.right * x + transform.forward * z).normalized : transform.forward;
        }
        else
        {
            moveDir = transform.right * x + transform.forward * z;
        }

        moveDir.y = 0f;

        // Animation States
        if (shiftHeld) anim.SetInteger("State", 1);
        else if (moveDir.sqrMagnitude > 0.0001f) anim.SetInteger("State", 2);
        else anim.SetInteger("State", 0);

        float speed = shiftHeld ? moveSpeed * 1.5f : moveSpeed;
        if (moveDir.sqrMagnitude > 0.0001f)
        {
            Vector3 targetPos = rb.position + moveDir.normalized * speed * Time.fixedDeltaTime;
            rb.MovePosition(targetPos);
        }
    }

    // ---------------- WIN CONDITION (UNCHANGED) ----------------
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Goal")
        {
            gameEnded = true;
            if (winTextObject != null) winTextObject.SetActive(true);
            
            // Free cursor on win
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            anim.SetInteger("State", 0);
            Debug.Log("YOU WIN!");
        }
    }
}