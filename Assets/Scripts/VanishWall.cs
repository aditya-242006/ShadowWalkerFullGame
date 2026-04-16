using UnityEngine;
using System.Collections;

public class VanishingWall : MonoBehaviour
{
    [Header("Settings")]
    public float vanishDelay = 5f;   // player must stand touching wall for 5 sec
    public float reappearDelay = 2f; // after player leaves, wait then reappear

    private Vector3 originalPos;
    private Quaternion originalRot;
    private Collider wallCollider;
    private bool playerTouching = false;
    private bool isDown = false;
    private float timer = 0f;

    private void Start()
    {
        originalPos = transform.position;
        originalRot = transform.rotation;

        wallCollider = GetComponent<Collider>();
        if (wallCollider == null)
        {
            Debug.LogError(gameObject.name + " has no collider!");
        }
        else if (wallCollider.isTrigger)
        {
            Debug.LogWarning(gameObject.name + " collider is Trigger. For blocking walls, uncheck Is Trigger.");
        }
    }

    private void Update()
    {
        if (!playerTouching || isDown) return;

        timer += Time.deltaTime;

        if (timer >= vanishDelay)
        {
            DropWall();
        }
    }

    private void DropWall()
    {
        isDown = true;
        playerTouching = false;
        timer = 0f;

        // drop to Y = -10 and disable collider so player can pass
        transform.position = new Vector3(originalPos.x, -10f, originalPos.z);
        if (wallCollider != null) wallCollider.enabled = false;

        Debug.Log(gameObject.name + " vanished.");
    }

    private IEnumerator ReappearAfterDelay()
    {
        yield return new WaitForSeconds(reappearDelay);

        // restore
        transform.position = originalPos;
        transform.rotation = originalRot;
        if (wallCollider != null) wallCollider.enabled = true;

        isDown = false;
        timer = 0f;

        Debug.Log(gameObject.name + " reappeared.");
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            playerTouching = true;
            timer = 0f;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            playerTouching = false;
            timer = 0f;

            if (isDown)
            {
                StartCoroutine(ReappearAfterDelay());
            }
        }
    }
}
