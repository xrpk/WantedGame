using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Character : MonoBehaviour, IPointerClickHandler
{
    public GameManager.CharacterType characterType;
    
    [Header("Visual Components")]
    public Image characterImage;
    public Text characterNameText;
    public GameObject highlightBorder;

    [Header("Movement")]
    private bool isMoving = false;
    private float movementSpeed = 0f;
    private Vector2 movementDirection;
    private RectTransform rectTransform;
    private RectTransform spawnAreaRect;
    private float directionChangeTimer = 0f;
    private float directionChangeInterval = 2f;

    private bool isHighlighted = false;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        if (isMoving && !isHighlighted)
        {
            MoveCharacter();
        }
    }

    public void Initialize(GameManager.CharacterType type, string uniqueName, bool shouldMove, float speed, RectTransform spawnArea)
    {
        characterType = type;
        isMoving = shouldMove;
        movementSpeed = speed;
        spawnAreaRect = spawnArea;
        
        if (characterImage != null)
        {
            characterImage.color = GameManager.GetCharacterColor(type);
        }

        if (characterNameText != null)
        {
            // Display the unique name (e.g., "Mario 1", "Luigi 3")
            characterNameText.text = uniqueName;
        }

        if (highlightBorder != null)
        {
            highlightBorder.SetActive(false);
        }

        if (isMoving)
        {
            ChooseRandomDirection();
        }
    }

    void MoveCharacter()
    {
        // Move in current direction
        rectTransform.anchoredPosition += movementDirection * movementSpeed * Time.deltaTime;

        // Check boundaries and bounce
        Vector2 pos = rectTransform.anchoredPosition;
        float halfWidth = spawnAreaRect.rect.width / 2 - 35;  // Reduced padding for more movement space
        float halfHeight = spawnAreaRect.rect.height / 2 - 35;  // Reduced padding for more movement space

        bool bounced = false;

        if (pos.x > halfWidth || pos.x < -halfWidth)
        {
            movementDirection.x = -movementDirection.x;
            pos.x = Mathf.Clamp(pos.x, -halfWidth, halfWidth);
            bounced = true;
        }

        if (pos.y > halfHeight || pos.y < -halfHeight)
        {
            movementDirection.y = -movementDirection.y;
            pos.y = Mathf.Clamp(pos.y, -halfHeight, halfHeight);
            bounced = true;
        }

        rectTransform.anchoredPosition = pos;

        // Randomly change direction
        if (!bounced)
        {
            directionChangeTimer += Time.deltaTime;
            if (directionChangeTimer >= directionChangeInterval)
            {
                ChooseRandomDirection();
                directionChangeTimer = 0f;
                directionChangeInterval = Random.Range(1.5f, 3.5f);
            }
        }
    }

    void ChooseRandomDirection()
    {
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        movementDirection = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)).normalized;
    }

    public void StopMovement()
    {
        isMoving = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (GameManager.Instance != null && !isHighlighted)
        {
            GameManager.Instance.OnCharacterClicked(characterType);
        }
    }

    public void Highlight()
    {
        isHighlighted = true;
        isMoving = false;
        
        if (highlightBorder != null)
        {
            highlightBorder.SetActive(true);
        }

        // Simple scale animation
        StartCoroutine(PulseAnimation());
    }

    System.Collections.IEnumerator PulseAnimation()
    {
        Vector3 originalScale = transform.localScale;
        Vector3 targetScale = originalScale * 1.3f;
        float duration = 0.5f;
        float elapsed = 0f;

        while (true)
        {
            // Scale up
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
                yield return null;
            }

            elapsed = 0f;

            // Scale down
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                transform.localScale = Vector3.Lerp(targetScale, originalScale, t);
                yield return null;
            }

            elapsed = 0f;
        }
    }
}