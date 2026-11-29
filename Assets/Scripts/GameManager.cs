
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoardManager))]
public class GameManager : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;

    private BoardManager boardManager;
    private InputAction moveAction;
    private bool moveInputActive;

    private void Awake()
    {
        boardManager = GetComponent<BoardManager>();

        if (inputActions == null)
        {
            Debug.LogError("GameManager requires an InputActionAsset.", this);
            enabled = false;
            return;
        }

        moveAction = inputActions.FindAction("Player/Move", throwIfNotFound: true);
    }

    private void OnEnable()
    {
        if (moveAction == null)
        {
            return;
        }

        moveAction.performed += OnMovePerformed;
        moveAction.canceled += OnMoveCanceled;
        moveAction.Enable();
    }

    private void OnDisable()
    {
        if (moveAction == null)
        {
            return;
        }

        moveAction.performed -= OnMovePerformed;
        moveAction.canceled -= OnMoveCanceled;
        moveAction.Disable();
    }

    private void Start()
    {
        Debug.Log("2048 Game Started!");
    }

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        if (moveInputActive)
        {
            return;
        }

        Vector2 input = context.ReadValue<Vector2>();
        if (input.sqrMagnitude < 0.25f)
        {
            return;
        }

        moveInputActive = true;
        Vector2Int direction;

        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
        {
            direction = new Vector2Int(input.x > 0f ? 1 : -1, 0);
        }
        else
        {
            direction = new Vector2Int(0, input.y > 0f ? 1 : -1);
        }

        boardManager.Move(direction);
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        moveInputActive = false;
    }
}
