using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerMove : MonoBehaviour
{
    [Header("Ruch")]
    public float moveSpeed = 5f;

    [Header("Ustawienia Lodu")]
    public float iceAcceleration = 10f; // Jak szybko nabieramy prędkości/hamujemy na lodzie (im mniej, tym bardziej ślisko)
    private bool _isOnIce = false;

    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;

    [Header("Fizyka")]
    public PhysicsMaterial2D normalMat;
    public PhysicsMaterial2D bouncyMat;
    public PhysicsMaterial2D slipperyMat;

    [Header("Zjeżdżanie (strome zbocza)")]
    public float slideSpeedMax = 7f;
    public float slideAccel = 5f;
    private bool _isSliding = false;
    private Vector2 _slopeNormalPerp;

    [Header("Sprite'y")]
    public Sprite KingStand;
    public Sprite KingWalk1;
    public Sprite KingWalk2;
    public Sprite KingCrouch;
    public Sprite KingJump1;
    public Sprite KingJump2;

    private float walkTimer = 0f;
    private int walkFrame = 0;
    public float walkFrameTime = 0.2f;

    [Header("Skok USTAWIENIA")]
    public float minJumpForce = 4f;
    public float maxJumpForce = 12f;
    public float chargeTimeMax = 2f;
    public int jumpSteps = 6; 

    [Header("Moc Skoku (Mnożniki)")]
    public float jumpHorizontalPower = 1.0f;
    public float jumpVerticalPower = 1.5f;

    private float _chargeTimer = 0f;
    private bool _isGrounded = true;
    private bool _isCharging = false;
    private int _facingDirection = 1;

    private bool _jumpRequested = false;
    private float _jumpCooldown = 0f;
    private List<ContactPoint2D> _contacts = new List<ContactPoint2D>();

    [Header("Cutscene / Sterowanie zewnętrzne")]
    public bool isCutsceneMode = false; // Czy jesteśmy w trybie cutscenki?
    public float externalInputX = 0f;   // Symulowane wejście (-1, 0, 1)

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        if (KingStand != null) _spriteRenderer.sprite = KingStand;
        _rb.sharedMaterial = normalMat;

        if (_spriteRenderer.flipX) _facingDirection = -1;
        else _facingDirection = 1;
    }

    void Update()
    {
        if (_jumpCooldown > 0) _jumpCooldown -= Time.deltaTime;

        if (_isSliding) return;

        if (_isGrounded && _jumpCooldown <= 0)
        {
            transform.rotation = Quaternion.identity;
            HandleChargingLogic();

            if (!_isCharging && !_jumpRequested)
            {
                HandleMovementLogic();
            }
        }
        else
        {
            // Animacje w locie
            if (_rb.linearVelocity.y > 0.1f)
            {
                if (KingJump1 != null) _spriteRenderer.sprite = KingJump1;
            }
            else if (_rb.linearVelocity.y < -0.1f)
            {
                if (KingJump2 != null) _spriteRenderer.sprite = KingJump2;
            }
        }
    }

    void FixedUpdate()
    {
        if (_isSliding)
        {
            _rb.AddForce(_slopeNormalPerp * slideAccel, ForceMode2D.Force);
        
            // Odpalamy dźwięk
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySlide();

            if (_rb.linearVelocity.magnitude > slideSpeedMax)
                _rb.linearVelocity = _rb.linearVelocity.normalized * slideSpeedMax;
        }
        else 
        {
            if (AudioManager.Instance != null) AudioManager.Instance.StopSlide();
        }

        if (_jumpRequested)
        {
            ApplyJumpPhysics();
            _jumpRequested = false;
        }
        else if (_isCharging && _isGrounded)
        {
            _rb.linearVelocity = new Vector2(0f, 0f);
        }
    }

    private void HandleChargingLogic()
    {
        bool up = false;
        if (Keyboard.current != null) up = Keyboard.current.wKey.isPressed;

        if (up && _isGrounded && !_isCharging)
        {
            _isCharging = true;
            _chargeTimer = 0f;
        }

        if (_isCharging)
        {
            _chargeTimer += Time.deltaTime;
            if (_chargeTimer > chargeTimeMax) _chargeTimer = chargeTimeMax;

            _spriteRenderer.sprite = KingCrouch;
            _spriteRenderer.flipX = _facingDirection < 0;

            if (!up)
            {
                _isCharging = false;
                _jumpRequested = true;
            }
        }
    }

    private void ApplyJumpPhysics()
    {
        bool left = Keyboard.current.aKey.isPressed;
        bool right = Keyboard.current.dKey.isPressed;

        float jumpX = 0f;
        if (right) jumpX = 1f;
        else if (left) jumpX = -1f;



        float rawT = _chargeTimer / chargeTimeMax; // Wartość 0.0 do 1.0

        // Zamieniamy 0-1 na konkretny indeks schodka ( 0, 1, 2, 3, 4, 5, 6, 7)
        float stepIndex = Mathf.Floor(rawT * jumpSteps);

        stepIndex = Mathf.Clamp(stepIndex, 0, jumpSteps - 1);


        float discreteT = 0f;
        if (jumpSteps > 1)
        {
            discreteT = stepIndex / (float)(jumpSteps - 1);
        }

        
        float currentJumpForce = Mathf.Lerp(minJumpForce, maxJumpForce, discreteT);

        // Debug
        Debug.Log($"Charge: {rawT:F2} | Step: {stepIndex+1} | Force: {currentJumpForce}");

        

        Vector2 jumpDir;
        if (jumpX == 0) jumpDir = new Vector2(0, jumpVerticalPower);
        else jumpDir = new Vector2(jumpX * jumpHorizontalPower, jumpVerticalPower);

        _rb.sharedMaterial = bouncyMat;
        transform.position += Vector3.up * 0.1f;
        _rb.linearVelocity = jumpDir * currentJumpForce;

        if (AudioManager.Instance != null) AudioManager.Instance.PlayJump();

        _isGrounded = false;
        _isSliding = false;
        _isOnIce = false;
        _chargeTimer = 0f;
        _jumpCooldown = 0.2f;

        if (KingJump1 != null) _spriteRenderer.sprite = KingJump1;
    }

    private void HandleMovementLogic()
    {
        float move = 0f;

        
        if (isCutsceneMode)
        {
            // Jeśli jest cutscenka, bierzemy sterowanie z naszej zmiennej, ignorujemy klawiaturę
            move = externalInputX;
        }
        else if (Keyboard.current != null)
        {
            // Normalne sterowanie
            if (Keyboard.current.aKey.isPressed) move = -1f;
            if (Keyboard.current.dKey.isPressed) move = 1f;
        }
        

       

        float targetSpeedX = move * moveSpeed;
        Vector2 currentVel = _rb.linearVelocity;

        if (_isOnIce)
        {
            float newX = Mathf.MoveTowards(currentVel.x, targetSpeedX, iceAcceleration * Time.deltaTime);
            _rb.linearVelocity = new Vector2(newX, currentVel.y);
        }
        else
        {
            currentVel.x = targetSpeedX;
            _rb.linearVelocity = currentVel;
        }

        // Obsługa Animacji 
        if (Mathf.Abs(move) > 0.01f)
        {
            _facingDirection = (move > 0) ? 1 : -1;
            walkTimer += Time.deltaTime;
            if (walkTimer >= walkFrameTime)
            {
                walkTimer = 0f;
                walkFrame = 1 - walkFrame;
            }
            _spriteRenderer.sprite = walkFrame == 0 ? KingWalk1 : KingWalk2;
            _spriteRenderer.flipX = _facingDirection < 0;
        }
        else
        {
            _spriteRenderer.sprite = KingStand;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 1. Sprawdzamy siłę uderzenia (prędkość z jaką postać uderza w ziemię)
        float impactForce = collision.relativeVelocity.y;

        if (_jumpCooldown > 0) return;
    
        // 2. Aktualizujemy stan (czy gracz stoi na ziemi)
        CheckGroundStatus(collision, true);
    
        // 3.  Graj dźwięk tylko przy mocnym upadku (> 8f) i ciszej (0.3f)
        if (_isGrounded && impactForce > 8f && AudioManager.Instance != null) 
        {
            AudioManager.Instance.PlayBounce(0.3f); // 0.3f to 30% głośności
        }
    
        
        if (_isGrounded && !_isSliding)
        {
            if (_rb.linearVelocity.y > 0)
            {
                Vector2 v = _rb.linearVelocity;
                v.y = 0;
                _rb.linearVelocity = v;
            }
        }
    }


    private void OnCollisionStay2D(Collision2D collision)
    {
        if (_jumpCooldown > 0) return;
        CheckGroundStatus(collision, false);
    }

    private void CheckGroundStatus(Collision2D collision, bool isEntering)
    {
        // Sprawdzamy czy obiekt, na którym stoimy ma tag "Ice"
        bool colliderIsIce = collision.gameObject.CompareTag("Ice");

        int contactCount = collision.GetContacts(_contacts);

        for (int i = 0; i < contactCount; i++)
        {
            ContactPoint2D contact = _contacts[i];

            // 1. Płaska ziemia (chodzenie)
            if (contact.normal.y > 0.9f)
            {
                _isGrounded = true;
                _isSliding = false;
                if (isEntering) _isCharging = false;

                if (colliderIsIce)
                {
                    // Chodzimy po lodzie
                    _isOnIce = true;
                    _rb.sharedMaterial = slipperyMat;
                }
                else
                {
                    // Normalne chodzenie
                    _isOnIce = false;
                    _rb.sharedMaterial = normalMat;
                }
                return;
            }
            // 2. Strome zbocze (zjeżdżanie)
            else if (contact.normal.y > 0.2f && contact.normal.y <= 0.9f)
            {
                _isGrounded = true;
                _isSliding = true;
                _isCharging = false;
                _isOnIce = false; // Zjeżdżanie nadpisuje logikę lodu (i tak używa slipperyMat)
                
                _rb.sharedMaterial = slipperyMat;
                
                _slopeNormalPerp = Vector2.Perpendicular(contact.normal).normalized;
                if (_slopeNormalPerp.y > 0) _slopeNormalPerp = -_slopeNormalPerp;
                return;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        _isGrounded = false;
        _isSliding = false;
        _isOnIce = false;
        _rb.sharedMaterial = bouncyMat;
    }
}