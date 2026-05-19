using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace PixelChainPlatformer
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class PixelPlatformerPlayer : MonoBehaviour
    {
        [Header("References")]
        public PixelLevelBuilder levelBuilder;

        [Header("Move")]
        public float moveSpeed = 7.5f;
        public float acceleration = 80f;
        public float jumpVelocity = 12f;
        public float climbSpeed = 4.6f;
        public Vector2 colliderSize = new(0.56f, 0.92f);

        [Header("Chain")]
        public float chainRange = 9.5f;
        public float chainPull = 38f;
        public float chainReleaseDistance = 0.65f;
        public Vector2 climbCheckPadding = new(0.18f, 0.12f);

        private Rigidbody2D body;
        private BoxCollider2D bodyCollider;
        private LineRenderer chainLine;
        private Vector2 moveInput;
        private float verticalInput;
        private Vector2 chainAnchor;
        private bool hasChain;
        private bool jumpPressed;
        private int groundContacts;
        private float normalGravityScale = 3.2f;

        private void Awake()
        {
            EnsureInitialized();
        }

        private void EnsureInitialized()
        {
            if (body != null && bodyCollider != null && chainLine != null)
            {
                return;
            }

            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<BoxCollider2D>();
            body.gravityScale = normalGravityScale;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            bodyCollider.size = colliderSize;

            chainLine = gameObject.GetComponent<LineRenderer>();
            if (chainLine == null)
            {
                chainLine = gameObject.AddComponent<LineRenderer>();
            }

            chainLine.enabled = false;
            chainLine.positionCount = 2;
            chainLine.startWidth = 0.045f;
            chainLine.endWidth = 0.025f;
            chainLine.material = new Material(Shader.Find("Sprites/Default"));
            chainLine.startColor = new Color(0.25f, 0.72f, 0.65f, 1f);
            chainLine.endColor = new Color(0.70f, 1f, 0.94f, 1f);
        }

        private void Update()
        {
            ReadInput();
            bool wantsClimb = Mathf.Abs(verticalInput) > 0.1f && IsNearClimbableHook();

            if (jumpPressed && groundContacts > 0 && !wantsClimb)
            {
                body.linearVelocity = new Vector2(body.linearVelocity.x, jumpVelocity);
            }

            if (MouseDownThisFrame())
            {
                TryAttachChain();
            }

            if (MouseUpThisFrame())
            {
                ReleaseChain();
            }

            UpdateChainLine();
        }

        private void FixedUpdate()
        {
            float targetVelocityX = moveInput.x * moveSpeed;
            float newVelocityX = Mathf.MoveTowards(body.linearVelocity.x, targetVelocityX, acceleration * Time.fixedDeltaTime);
            body.linearVelocity = new Vector2(newVelocityX, body.linearVelocity.y);

            if (IsNearClimbableHook() && Mathf.Abs(verticalInput) > 0.1f)
            {
                body.gravityScale = 0f;
                body.linearVelocity = new Vector2(body.linearVelocity.x * 0.86f, verticalInput * climbSpeed);
            }
            else
            {
                body.gravityScale = normalGravityScale;
            }

            if (hasChain)
            {
                Vector2 center = body.worldCenterOfMass;
                Vector2 toAnchor = chainAnchor - center;
                body.AddForce(toAnchor.normalized * chainPull, ForceMode2D.Force);

                if (toAnchor.magnitude < chainReleaseDistance || toAnchor.magnitude > chainRange * 1.25f)
                {
                    ReleaseChain();
                }
            }
        }

        public void ResetToStart()
        {
            EnsureInitialized();

            if (levelBuilder == null)
            {
                levelBuilder = FindFirstObjectByType<PixelLevelBuilder>();
            }

            transform.position = levelBuilder != null ? levelBuilder.GetStartWorldPosition() : Vector3.zero;
            body.linearVelocity = Vector2.zero;
            ReleaseChain();
        }

        public void ConfigureCollider(Vector2 size)
        {
            colliderSize = new Vector2(Mathf.Max(0.1f, size.x), Mathf.Max(0.1f, size.y));
            EnsureInitialized();
            bodyCollider.size = colliderSize;
        }

        private void ReadInput()
        {
            float x = 0f;
            float y = 0f;
            jumpPressed = false;

#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                {
                    x -= 1f;
                }

                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                {
                    x += 1f;
                }

                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
                {
                    y += 1f;
                }

                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
                {
                    y -= 1f;
                }

                jumpPressed = keyboard.spaceKey.wasPressedThisFrame;
            }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
            x += Input.GetAxisRaw("Horizontal");
            y += Input.GetAxisRaw("Vertical");
            jumpPressed = jumpPressed || Input.GetButtonDown("Jump");
#endif

            moveInput = new Vector2(Mathf.Clamp(x, -1f, 1f), 0f);
            verticalInput = Mathf.Clamp(y, -1f, 1f);
        }

        private bool MouseDownThisFrame()
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetMouseButtonDown(0);
#else
            return false;
#endif
        }

        private bool MouseUpThisFrame()
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetMouseButtonUp(0);
#else
            return false;
#endif
        }

        private Vector2 MouseWorldPosition()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return transform.position;
            }

#if ENABLE_INPUT_SYSTEM
            Vector2 screen = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#elif ENABLE_LEGACY_INPUT_MANAGER
            Vector2 screen = Input.mousePosition;
#else
            Vector2 screen = Vector2.zero;
#endif

            return camera.ScreenToWorldPoint(screen);
        }

        private void TryAttachChain()
        {
            Vector2 mouseWorld = MouseWorldPosition();
            Vector2 center = body.worldCenterOfMass;
            PixelHook[] hooks = FindObjectsByType<PixelHook>(FindObjectsSortMode.None);
            PixelHook bestHook = null;
            float bestMouseDistance = float.MaxValue;

            foreach (PixelHook hook in hooks)
            {
                Vector2 hookPosition = hook.transform.position;
                float playerDistance = Vector2.Distance(center, hookPosition);
                float mouseDistance = Vector2.Distance(mouseWorld, hookPosition);
                if (playerDistance <= chainRange && mouseDistance < 0.75f && mouseDistance < bestMouseDistance)
                {
                    bestHook = hook;
                    bestMouseDistance = mouseDistance;
                }
            }

            if (bestHook == null)
            {
                ReleaseChain();
                return;
            }

            chainAnchor = bestHook.transform.position;
            hasChain = true;
        }

        private bool IsNearClimbableHook()
        {
            if (bodyCollider == null)
            {
                return false;
            }

            Bounds bounds = bodyCollider.bounds;
            Vector2 center = new(bounds.center.x, bounds.center.y);
            Vector2 size = new(bounds.size.x + climbCheckPadding.x, bounds.size.y + climbCheckPadding.y);
            Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f);

            foreach (Collider2D hit in hits)
            {
                PixelHook hook = hit.GetComponent<PixelHook>();
                if (hook != null && hook.climbable)
                {
                    return true;
                }
            }

            return false;
        }

        private void ReleaseChain()
        {
            hasChain = false;
            if (chainLine != null)
            {
                chainLine.enabled = false;
            }
        }

        private void UpdateChainLine()
        {
            if (!hasChain || chainLine == null)
            {
                return;
            }

            chainLine.enabled = true;
            chainLine.SetPosition(0, transform.position);
            chainLine.SetPosition(1, chainAnchor);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            AddGroundContact(collision);
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            AddGroundContact(collision);
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            groundContacts = Mathf.Max(0, groundContacts - 1);
        }

        private void AddGroundContact(Collision2D collision)
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.55f)
                {
                    groundContacts = 1;
                    return;
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<PixelHazard>() != null)
            {
                ResetToStart();
            }

            if (other.GetComponent<PixelCoin>() != null)
            {
                Destroy(other.gameObject);
            }

            if (other.GetComponent<PixelGoal>() != null)
            {
                Debug.Log("Stage Clear");
                ResetToStart();
            }
        }
    }
}
