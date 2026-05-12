using UnityEngine;

public class CoalMove : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    public SpriteRenderer coalSprite;
    public AudioClip diamondClip;  


    private bool passedHole = false;
    private bool inForge = false;
    private bool isDiamond = false;
    private float randomTargetPressure;
    private Rigidbody2D rb;
    private WaveMove currentWave;
    private float waveOffsetY;
    private bool isOnWave = false;

    private float leftBound;
    private float rightBound;
    private float bottomBound;
    private float topBound;

    private ForgeManager forgeManager;
    private Vector3 forgeCenterPos;

    void Start()
    {
        

        rb = GetComponent<Rigidbody2D>();
        randomTargetPressure = Random.Range(2f, 8f);

        if (coalSprite != null)
        {
            coalSprite.color = new Color(0.2f, 0.2f, 0.2f);
        }

        rb.linearVelocity = new Vector2(moveSpeed, 0);

        Camera cam = Camera.main;
        if (cam != null)
        {
            leftBound = cam.ViewportToWorldPoint(new Vector3(0, 0, 0)).x;
            rightBound = cam.ViewportToWorldPoint(new Vector3(1, 0, 0)).x;
            bottomBound = cam.ViewportToWorldPoint(new Vector3(0, 0, 0)).y;
            topBound = cam.ViewportToWorldPoint(new Vector3(0, 1, 0)).y;
        }

        forgeManager = FindObjectOfType<ForgeManager>();

        GameObject forgeBox = GameObject.Find("ForgeBox");
        if (forgeBox != null)
        {
            forgeCenterPos = forgeBox.transform.position;
        }
    }

    void FixedUpdate()
    {
        if (isDiamond) return;

        if (!inForge)
        {
            // Update gravity based on whether coal is on wave
            if (!isOnWave && currentWave == null)
            {
                rb.gravityScale = 1;
            }
            else
            {
                rb.gravityScale = 0;
            }

            // Keep moving right
            Vector2 vel = rb.linearVelocity;
            vel.x = moveSpeed;
            rb.linearVelocity = vel;

            // Ride wave if on it
            if (currentWave != null && !passedHole)
            {
                Vector3 pos = transform.position;
                pos.y = currentWave.transform.position.y + waveOffsetY;
                transform.position = pos;
                rb.linearVelocity = new Vector2(moveSpeed, 0);
                rb.gravityScale = 0;
            }

            KeepInBounds();
        }
    }

    void KeepInBounds()
    {
        Vector3 pos = transform.position;

        if (pos.x < leftBound - 1f || pos.x > rightBound + 1f)
        {
            Destroy(gameObject);
            return;
        }

        if (pos.y < bottomBound + 0.2f)
        {
            pos.y = bottomBound + 0.2f;
            if (rb.linearVelocity.y < 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
            }
        }

        if (pos.y > topBound - 0.2f)
        {
            pos.y = topBound - 0.2f;
            if (rb.linearVelocity.y > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
            }
        }

        transform.position = pos;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Wave"))
        {
            isOnWave = true;
            currentWave = other.gameObject.GetComponent<WaveMove>();
            waveOffsetY = transform.position.y - currentWave.transform.position.y;
            rb.gravityScale = 0;
            rb.linearVelocity = new Vector2(moveSpeed, 0);
        }

        if (other.gameObject.name == "RightWall")
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Wave"))
        {
            isOnWave = true;
        }
    }

    void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Wave"))
        {
            isOnWave = false;
            currentWave = null;
            rb.gravityScale = 1;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "ForgeBox" && !inForge && !isDiamond)
        {
            if (forgeManager != null && forgeManager.IsForgeOccupied())
            {
                Destroy(gameObject);
                return;
            }

            inForge = true;
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0;
            rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY;

            // Teleport to forge and bring to front
            Vector3 pos = forgeCenterPos;
            pos.z = -1;
            transform.position = pos;

            if (forgeManager != null)
            {
                forgeManager.CoalArrived(this);
            }
        }
    }

    public void UpdateColor(float currentPressure)
    {
        if (coalSprite == null) return;

        float difference = Mathf.Abs(currentPressure - randomTargetPressure);

        if (difference < 1f)
        {
            coalSprite.color = new Color(0.4f, 0.7f, 1f);
        }
        else if (difference < 2f)
        {
            coalSprite.color = new Color(0.5f, 0.6f, 0.9f);
        }
        else if (difference < 3f)
        {
            coalSprite.color = new Color(0.6f, 0.6f, 0.8f);
        }
        else
        {
            coalSprite.color = new Color(1f, 0.4f, 0.4f);
        }
    }

    public void MakeDiamond()
    {
        isDiamond = true;

        if (coalSprite != null)
        {
            coalSprite.color = new Color(0.7f, 0.9f, 1f);
        }

        // Play sound clip
        if (diamondClip != null)
        {
            AudioSource.PlayClipAtPoint(diamondClip, transform.position);
        }

        TimerScript timer = FindObjectOfType<TimerScript>();
        timer.AddDiamond();

        if (forgeManager != null)
        {
            forgeManager.CoalFinished();
        }

        Destroy(gameObject, 0.2f);
    }

    public float GetTargetPressure()
    {
        return randomTargetPressure;
    }

    public bool IsInForge()
    {
        return inForge;
    }
}