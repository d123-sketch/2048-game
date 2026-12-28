
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(BoardManager))]
public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Playing,
        Won,
        Lost
    }

    [SerializeField] private InputActionAsset inputActions;

    private BoardManager boardManager;
    private InputAction moveAction;
    private InputAction restartAction;
    private RectTransform endGamePanel;
    private TMP_Text endGameText;
    private bool moveInputActive;

    public GameState State { get; private set; } = GameState.Playing;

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
        restartAction = inputActions.FindAction("Player/Restart", throwIfNotFound: true);
    }

    private void OnEnable()
    {
        if (moveAction == null || restartAction == null)
        {
            return;
        }

        moveAction.performed += OnMovePerformed;
        moveAction.canceled += OnMoveCanceled;
        moveAction.Enable();
        restartAction.performed += OnRestartPerformed;
        restartAction.Enable();
    }

    private void OnDisable()
    {
        if (moveAction == null || restartAction == null)
        {
            return;
        }

        moveAction.performed -= OnMovePerformed;
        moveAction.canceled -= OnMoveCanceled;
        moveAction.Disable();
        restartAction.performed -= OnRestartPerformed;
        restartAction.Disable();
    }

    private void Start()
    {
        CreateEndGamePanel();
        Debug.Log($"{boardManager.WinningTileValue} Game Started!");
    }

    private void OnRestartPerformed(InputAction.CallbackContext context)
    {
        if (State != GameState.Playing)
        {
            RestartGame();
        }
    }

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        if (State != GameState.Playing || moveInputActive)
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
        CheckGameEnd();
    }

    private void CheckGameEnd()
    {
        if (boardManager.HasWinningTile())
        {
            EndGame(GameState.Won);
        }
        else if (!boardManager.HasAvailableMoves())
        {
            EndGame(GameState.Lost);
        }
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        moveInputActive = false;
    }

    private void CreateEndGamePanel()
    {
        GameObject panelObject = new GameObject(
            "End Game Overlay",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image)
        );
        endGamePanel = panelObject.GetComponent<RectTransform>();
        endGamePanel.SetParent(boardManager.BoardRect, false);
        endGamePanel.anchorMin = Vector2.zero;
        endGamePanel.anchorMax = Vector2.one;
        endGamePanel.offsetMin = Vector2.zero;
        endGamePanel.offsetMax = Vector2.zero;
        panelObject.GetComponent<Image>().color = new Color(0.29f, 0.27f, 0.25f, 0.88f);

        endGameText = CreateText("End Game Message", endGamePanel, 36f);
        SetCenteredRect(endGameText.rectTransform, new Vector2(360f, 70f), new Vector2(0f, 42f));

        GameObject buttonObject = new GameObject(
            "Restart Button",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Button)
        );
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.SetParent(endGamePanel, false);
        SetCenteredRect(buttonRect, new Vector2(180f, 56f), new Vector2(0f, -38f));

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = new Color(0.93f, 0.81f, 0.61f);
        Button restartButton = buttonObject.GetComponent<Button>();
        restartButton.targetGraphic = buttonImage;
        restartButton.onClick.AddListener(RestartGame);

        TMP_Text buttonText = CreateText("Restart Button Label", buttonRect, 22f);
        buttonText.text = "Try Again";
        buttonText.color = new Color32(119, 110, 101, 255);
        buttonText.rectTransform.anchorMin = Vector2.zero;
        buttonText.rectTransform.anchorMax = Vector2.one;
        buttonText.rectTransform.offsetMin = Vector2.zero;
        buttonText.rectTransform.offsetMax = Vector2.zero;

        endGamePanel.gameObject.SetActive(false);
    }

    private static TMP_Text CreateText(string objectName, Transform parent, float fontSize)
    {
        GameObject textObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI)
        );
        textObject.transform.SetParent(parent, false);

        TMP_Text text = textObject.GetComponent<TMP_Text>();
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        return text;
    }

    private static void SetCenteredRect(RectTransform rect, Vector2 size, Vector2 position)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
    }

    private void EndGame(GameState result)
    {
        State = result;
        endGameText.text = result == GameState.Won ? "You Win!" : "Game Over";
        endGamePanel.gameObject.SetActive(true);
    }

    private void RestartGame()
    {
        boardManager.ResetBoard();
        State = GameState.Playing;
        moveInputActive = false;
        endGamePanel.gameObject.SetActive(false);
    }
}
