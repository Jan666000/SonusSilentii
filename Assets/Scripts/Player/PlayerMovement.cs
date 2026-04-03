using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    SaveManager saveManager;
    private InputSystem_Actions inputActions;
    private Rigidbody2D rb;

    [SerializeField] private float movementSpeed = 50f;
    [SerializeField] private float interactableDistance = 2f;

    [SerializeField] private Animator animator;

    public bool canMove = true;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        saveManager = GameObject.Find("SaveManager").GetComponent<SaveManager>();
        inputActions = new InputSystem_Actions();
    }

    private void Start()
    {
        transform.position = saveManager.playerPos;
    }
    private void OnEnable()
    {
        inputActions.Enable();

        inputActions.TopdownPlayer.Walking.performed += OnMovePerformed;
        inputActions.TopdownPlayer.Walking.canceled += OnMoveCanceled;
        inputActions.TopdownPlayer.Interact.performed += OnInteract;
    }

    private void OnDisable()
    {
        inputActions.TopdownPlayer.Walking.performed -= OnMovePerformed;
        inputActions.TopdownPlayer.Walking.canceled -= OnMoveCanceled;
        inputActions.TopdownPlayer.Interact.performed -= OnInteract;

        inputActions.Disable();
    }

    private void FixedUpdate()
    {
        if (canMove) 
        {
            UpdateMovement();
            UpdateAnimation();
        }
    }

    private void UpdateMovement()
    {
        if (moveInput.sqrMagnitude < 0.01f)
            rb.linearVelocity = Vector2.zero;
        else 
        {
            rb.linearVelocity = moveInput.normalized * movementSpeed;
            saveManager.playerPos = transform.position;
        }
    }

    private void UpdateAnimation()
    {
        animator.SetBool("isRunning", moveInput != Vector2.zero);

        if (moveInput == Vector2.zero)
            return;

        if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
        {
            animator.SetInteger("Direction", 3);

            transform.localScale = new Vector3(
                moveInput.x > 0 ? 0.5f : -0.5f,
                0.5f,
                1f
            );
        }
        else
        {
            if (moveInput.y > 0)
                animator.SetInteger("Direction", 1);
            else
                animator.SetInteger("Direction", 5);

            transform.localScale = new Vector3(0.5f, 0.5f, 1f);
        }
    }

    private void OnMovePerformed(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        moveInput = Vector2.zero;
    }

    private void OnInteract(InputAction.CallbackContext ctx)
    {
        Interact();
    }

    private void Interact()
    {
        var interactables = GameObject.FindGameObjectsWithTag("Interactable");
        if (interactables == null || interactables.Length == 0)
            return;

        GameObject closest = interactables
            .OrderBy(obj => Vector3.Distance(transform.position, obj.transform.position))
            .First();

        if (Vector2.Distance(transform.position, closest.transform.position) <= interactableDistance) 
        {
            saveManager.SaveGameData();
            closest.GetComponent<Interactable>()?.Interacted();
        } 
    }
}