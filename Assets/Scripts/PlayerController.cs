using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public Animator anim;
    public Rigidbody2D rb;
    public UIScript UIScript;

    [SerializeField] private AudioSource AudioSource;
    [SerializeField] private AudioClip JumpSound, ShootSound, CoinSound, LivesSound, HitSound;

    public GameObject graple;
    public Transform grapleSpawnPoint;

    public float respawnPointX;
    public float respawnPointY;
    public float iFrames = 1;

    public int coins;
    public int lives;
    public int energy = 100;
    public int defeatedEnemies = 0;
    public float gravityScale;
    //public List<GameObject> bulletPool = new List<GameObject>();

    [Header("Move Info")]
    [SerializeField] private float speed = 5;
    [SerializeField] private float swingSpeed = 16;
    [SerializeField] private float JumpForce = 8;

    [SerializeField] public bool canMove = true;
    [SerializeField] public bool isShooting = false;
    [SerializeField] private float MoveLockTime = 0.05f;
    private Coroutine LockRoutine;
    [SerializeField] private float DyingTime = 3;
    private bool dying = false;

    [SerializeField] private bool canWallSlide;
    [SerializeField] private bool canWallJump = true;
    [SerializeField] private bool isWallSliding;

    public bool facingRight = true;
    [SerializeField] private float movingInput;
    public int facingDirection = 1;
    [SerializeField] private Vector2 wallJumpDirection;

    [Header("CollisionInfo")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius;
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private bool isGrounded;

    [SerializeField] private Transform wallCheck;
    [SerializeField] private float wallCheckDistance;
    [SerializeField] private bool isWallDetected;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();

        UIScript.Lives(lives);

        respawnPointX = transform.position.x;
        respawnPointY = transform.position.y;

        gravityScale = rb.gravityScale;
    }

    // Update is called once per frame
    void Update()
    {
        CollisionCheck();
        CheckInput();
        FlipController();
        AnimatorController();
        UIUpdate();
        if (iFrames >= 0)
        iFrames -= Time.deltaTime;
    }

    private void UIUpdate()
    {
        UIScript.Lives(lives);
        UIScript.Money(coins);
        if (energy > 1)
            energy = 1;
        UIScript.Energy(energy);
    }

    private void AnimatorController()
    {
        bool isMoving = movingInput != 0;

        anim.SetFloat("yVelocity", rb.linearVelocity.y);
        anim.SetBool("IsGrounded", isGrounded);
        anim.SetBool("IsMoving", isMoving);
        anim.SetBool("IsWallSliding", isWallSliding);
        if (rb.gravityScale == 0)
        {
            isShooting = true;
        }
        else
        {
            isShooting = false;
        }
        anim.SetBool("isShooting", isShooting);
    }

    void FixedUpdate()
    {

        if (isWallDetected && canWallSlide && !Input.GetKey(KeyCode.Space) && canMove)
        {
            isWallSliding = true;
            rb.linearVelocity = new Vector2(movingInput * speed, rb.linearVelocity.y * 0.2f);
        }
        else
        {
            isWallSliding = false;
            Move();
        }

        if (Input.GetAxis("Vertical") < 0)
            canWallSlide = false;
    }

    private void CheckInput()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            AudioSource.clip = JumpSound;
            AudioSource.Play();
            Jump(JumpForce);
        }
        else if (Input.GetKeyDown(KeyCode.Space) && isWallDetected && !isGrounded && canWallJump)
        {
            WallJump();
        }

        if (canMove == true)
        {
            movingInput = Input.GetAxisRaw("Horizontal");
            if (!isWallSliding)
                Shoot();
        }

        if (Input.GetKeyDown(KeyCode.Escape) && Time.timeScale==1)
        {
            UIScript.OpenPauseScreen();
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && Time.timeScale != 1)
        {
            UIScript.ClosePauseScreen();
        }
    }

    public IEnumerator MoveLock(float waitTime)
    {
        canMove = false;
        isWallSliding = false;
        yield return new WaitForSeconds(waitTime);
        canMove = true;
        if (rb.gravityScale <= 0)
        {
            rb.gravityScale = gravityScale;
        }
    }

    private void Move()
    {
        if (canMove == true)
            rb.linearVelocity = new Vector2(movingInput * speed, rb.linearVelocity.y);
    }

    void FlipController()
    {
        if (isGrounded && isWallDetected)
        {
            if (!facingRight && movingInput > 0)
                Flip();
            else if (facingRight && movingInput < 0)
                Flip();
        }

        if (movingInput > 0 && facingRight)
            Flip();
        else if (movingInput < 0 && !facingRight)
            Flip();
    }

    void Flip()
    {
        facingDirection = -facingDirection;
        facingRight = !facingRight;
        wallCheckDistance = -wallCheckDistance;

        transform.Rotate(0, 180, 0);
    }

    public void Jump(float JumpMagnitude)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, JumpMagnitude);
    }

    private void WallJump()
    {
        AudioSource.clip = JumpSound;
        AudioSource.Play();

        Vector2 direction = new Vector2(wallJumpDirection.x * -transform.right.x, wallJumpDirection.y);

        rb.linearVelocity = Vector2.zero;

        if (LockRoutine != null)
        {
            StopCoroutine(LockRoutine);
        }

        LockRoutine = StartCoroutine(MoveLock(MoveLockTime));

        rb.AddForce(direction, ForceMode2D.Impulse);
    }

    private void Shoot()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && energy > 0 && Time.timeScale!=0)
        {
            AudioSource.clip = ShootSound;
            AudioSource.Play();
            
            GameObject temp = Instantiate(graple, grapleSpawnPoint.position, transform.rotation);
            temp.SetActive(true);
            temp.transform.position = grapleSpawnPoint.position;
            temp.transform.rotation = transform.rotation;
            Rigidbody2D rbtemp = temp.GetComponent<Rigidbody2D>();
            rbtemp.AddForce(transform.right * 30, ForceMode2D.Impulse);
            if (Input.GetKey(KeyCode.W))
                rbtemp.AddForce(transform.up * 20, ForceMode2D.Impulse);
            temp.GetComponent<Graple>().Init(this);
            energy--;
            canMove = false;
            rb.gravityScale = 0;
            rb.linearVelocity = Vector2.zero;
        }
    }

    public void Swing(Vector3 swingPoint)
    {
        Vector2 swingDirection = (swingPoint - transform.position);
        if (LockRoutine != null)
        {
            StopCoroutine(LockRoutine);
        }
        
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(swingDirection.normalized * swingSpeed, ForceMode2D.Impulse);
        float timeToPoint = swingDirection.magnitude/(0+swingSpeed);
        LockRoutine = StartCoroutine(MoveLock(timeToPoint));
    }

    private void CollisionCheck()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround);
        isWallDetected = Physics2D.Raycast(wallCheck.position, Vector2.right, wallCheckDistance, whatIsGround);

        if (!isGrounded)
            canWallSlide = true;
        else
            canWallSlide = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        Gizmos.DrawLine(wallCheck.position, new Vector3(wallCheck.position.x + wallCheckDistance,
                                                        wallCheck.position.y,
                                                        wallCheck.position.z));
    }

    public void SetRespawn()
    {
        respawnPointX = transform.position.x;
        respawnPointY = transform.position.y;
    }

    public void Died()
    {
        if (!dying && iFrames <= 0)
        {
            lives--;
            UIScript.Lives(lives);
            UIScript.ClosePauseScreen();
            StartCoroutine(DyingRoutine());
        }
    }

    public IEnumerator DyingRoutine()
    {
        AudioSource.clip = HitSound;
        AudioSource.Play();
        
        canMove = false;
        dying = true;
        anim.SetBool("dying", dying);

        rb.linearVelocity = Vector2.zero;
        rb.AddForceY(10);
        float dir = facingDirection;
        rb.AddForceX(dir * 100);

        yield return new WaitForSeconds(DyingTime);

        CheckIfGameOver();
        dying = false;
        anim.SetBool("dying", dying);
        canMove = true;
        iFrames = 1;
        transform.position = new Vector3(respawnPointX, respawnPointY, 0);
        rb.linearVelocity = Vector2.zero;

    }

    public void AddCoins(int value)
    {
        coins += value;
        AudioSource.clip = CoinSound;
        AudioSource.Play();
    }

    public void AddLives(int value)
    {
        lives += value;
        AudioSource.clip = LivesSound;
        AudioSource.Play();
    }

    public void CheckIfGameOver()
    {
        if (lives <= 0)
        {
            UIScript.ActivateDeathScreen();
        }
    }

    public void Win()
    {
        canMove = false;
        UIScript.WinSequence(coins, lives, defeatedEnemies);
        Time.timeScale = 0;
    }
}

