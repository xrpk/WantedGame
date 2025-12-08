using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game Settings")]
    public int startingTime = 7;
    public int timeRewardCorrect = 3;
    public int timePenaltyWrong = 10;
    public int maxTime = 40;
    public int maxScore = 9999;

    [Header("Difficulty Progression")]
    public int baseCharacterCount = 10;
    public int charactersPerLevel = 4;
    public int maxCharacters = 60;
    public int movementStartLevel = 3;  // Characters start moving at level 3
    public float baseMovementSpeed = 50f;
    public float movementSpeedIncrease = 15f;

    [Header("UI References")]
    public Text scoreText;
    public Text timerText;
    public Text levelText;
    public Text gameOverText;
    public Image wantedPosterImage;
    public GameObject gameOverPanel;

    [Header("Character Prefab")]
    public GameObject characterPrefab;

    [Header("Spawn Area")]
    public RectTransform spawnArea;

    private float currentTime;
    private int currentScore;
    private int currentLevel;
    private bool isGameActive;
    private CharacterType targetCharacter;
    private List<Character> spawnedCharacters = new List<Character>();
    private bool hasReachedMaxScore = false;

    // Track used names to ensure uniqueness
    private List<string> usedNames = new List<string>();
    private int nameCounter = 1;

    public enum CharacterType
    {
        Mario,
        Luigi,
        Yoshi,
        Wario
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Don't auto-start - wait for StartScreen to call StartNewGame()
        // StartNewGame();
    }

    void Update()
    {
        if (isGameActive)
        {
            currentTime -= Time.deltaTime;
            
            // Debug every second
            if (Mathf.FloorToInt(currentTime) != Mathf.FloorToInt(currentTime + Time.deltaTime))
            {
                Debug.Log("Timer: " + Mathf.Ceil(currentTime) + "s");
            }
            
            if (currentTime <= 0)
            {
                currentTime = 0;
                GameOver();
            }

            UpdateUI();
        }
    }

    public void StartNewGame()
    {
        currentTime = startingTime;
        currentScore = 0;
        currentLevel = 1;
        isGameActive = true;
        hasReachedMaxScore = false;
        nameCounter = 1;
        usedNames.Clear();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        SpawnNewLevel();
    }

    void SpawnNewLevel()
    {
        // Clear previous characters
        foreach (Character character in spawnedCharacters)
        {
            if (character != null)
                Destroy(character.gameObject);
        }
        spawnedCharacters.Clear();
        usedNames.Clear();
        nameCounter = 1;

        // Choose random target
        targetCharacter = (CharacterType)Random.Range(0, 4);
        UpdateWantedPoster();

        // Calculate number of characters for this level
        int characterCount = Mathf.Min(baseCharacterCount + (currentLevel - 1) * charactersPerLevel, maxCharacters);

        // Determine if characters should move
        bool shouldMove = currentLevel >= movementStartLevel;
        float movementSpeed = shouldMove ? baseMovementSpeed + ((currentLevel - movementStartLevel) * movementSpeedIncrease) : 0f;

        // Track used positions to ensure better distribution
        List<Vector2> usedPositions = new List<Vector2>();

        Debug.Log("SPAWNING TARGET: " + targetCharacter.ToString() + " for Level " + currentLevel);

        // Create list of all character types to spawn
        List<CharacterType> charactersToSpawn = new List<CharacterType>();
        
        // Add target character once
        charactersToSpawn.Add(targetCharacter);
        
        // Add other characters (not target)
        for (int i = 1; i < characterCount; i++)
        {
            CharacterType typeToSpawn;
            do
            {
                typeToSpawn = (CharacterType)Random.Range(0, 4);
            } while (typeToSpawn == targetCharacter);
            
            charactersToSpawn.Add(typeToSpawn);
        }
        
        // SHUFFLE the list so target appears in random position
        for (int i = charactersToSpawn.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            CharacterType temp = charactersToSpawn[i];
            charactersToSpawn[i] = charactersToSpawn[randomIndex];
            charactersToSpawn[randomIndex] = temp;
        }
        
        // Now spawn in shuffled order
        foreach (CharacterType type in charactersToSpawn)
        {
            SpawnCharacter(type, usedPositions, shouldMove, movementSpeed);
        }
    }

    void SpawnCharacter(CharacterType type, List<Vector2> usedPositions, bool shouldMove, float movementSpeed)
    {
        if (characterPrefab == null || spawnArea == null)
            return;

        GameObject obj = Instantiate(characterPrefab, spawnArea);
        Character character = obj.GetComponent<Character>();
        
        if (character != null)
        {
            // Generate unique name
            string uniqueName = GenerateUniqueName(type);
            
            // Get well-distributed position
            RectTransform rectTransform = obj.GetComponent<RectTransform>();
            Vector2 position = GetWellDistributedPosition(usedPositions);
            rectTransform.anchoredPosition = position;
            usedPositions.Add(position);

            // Initialize character with movement settings
            character.Initialize(type, uniqueName, shouldMove, movementSpeed, spawnArea);

            spawnedCharacters.Add(character);
        }
    }

    Vector2 GetWellDistributedPosition(List<Vector2> usedPositions)
    {
        Vector2 position;
        int attempts = 0;
        float minDistance = 85f;
        
        // Use multiple grid sizes to prevent patterns
        int[] gridSizes = { 3, 4, 5 };
        int gridSize = gridSizes[Random.Range(0, gridSizes.Length)];
        
        // Use same boundaries as movement (consistent padding)
        float usableWidth = spawnArea.rect.width - 70;  // Total padding: 35px on each side
        float usableHeight = spawnArea.rect.height - 70;  // Total padding: 35px on each side
        
        float cellWidth = usableWidth / gridSize;
        float cellHeight = usableHeight / gridSize;

        do
        {
            if (attempts < 50)
            {
                // Try grid-based placement first
                int gridX = Random.Range(0, gridSize);
                int gridY = Random.Range(0, gridSize);
                
                float baseX = -usableWidth / 2 + (gridX * cellWidth);
                float baseY = -usableHeight / 2 + (gridY * cellHeight);
                
                float randomX = baseX + Random.Range(20f, cellWidth - 20f);
                float randomY = baseY + Random.Range(20f, cellHeight - 20f);
                
                position = new Vector2(randomX, randomY);
            }
            else
            {
                // Fallback to completely random (using same boundaries)
                position = new Vector2(
                    Random.Range(-usableWidth / 2 + 35, usableWidth / 2 - 35),
                    Random.Range(-usableHeight / 2 + 35, usableHeight / 2 - 35)
                );
            }
            
            attempts++;

            if (attempts > 100) 
                break;

        } while (IsTooClose(position, usedPositions, minDistance));

        return position;
    }

    bool IsTooClose(Vector2 position, List<Vector2> usedPositions, float minDistance)
    {
        foreach (Vector2 usedPos in usedPositions)
        {
            if (Vector2.Distance(position, usedPos) < minDistance)
                return true;
        }
        return false;
    }

    string GenerateUniqueName(CharacterType type)
    {
        string baseName = GetCharacterName(type);
        string uniqueName;
        
        // Add number to make unique
        do
        {
            uniqueName = baseName + " " + nameCounter;
            nameCounter++;
        } while (usedNames.Contains(uniqueName));
        
        usedNames.Add(uniqueName);
        return uniqueName;
    }

    public void OnCharacterClicked(CharacterType clickedType)
    {
        if (!isGameActive)
            return;

        if (clickedType == targetCharacter)
        {
            // Correct answer - ALWAYS increase score and level
            currentTime = Mathf.Min(currentTime + timeRewardCorrect, maxTime);
            
            // Increase score
            if (!hasReachedMaxScore)
            {
                currentScore += 100 * currentLevel;
                if (currentScore >= maxScore)
                {
                    currentScore = maxScore;
                    hasReachedMaxScore = true;
                }
            }

            // ALWAYS increase level (even after max score)
            currentLevel++;
            Debug.Log("LEVEL UP! Now at level: " + currentLevel);

            SpawnNewLevel();
        }
        else
        {
            // Wrong answer
            currentTime = Mathf.Max(currentTime - timePenaltyWrong, 0);
            
            if (currentTime <= 0)
            {
                GameOver();
            }
        }
    }

    void UpdateWantedPoster()
    {
        if (wantedPosterImage != null)
        {
            wantedPosterImage.color = GetCharacterColor(targetCharacter);
        }
    }

    void GameOver()
    {
        isGameActive = false;

        // Stop all character movement
        foreach (Character character in spawnedCharacters)
        {
            if (character != null)
                character.StopMovement();
        }

        // Reveal the correct character(s)
        foreach (Character character in spawnedCharacters)
        {
            if (character != null && character.characterType == targetCharacter)
            {
                character.Highlight();
            }
        }

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (gameOverText != null)
            gameOverText.text = "Game Over!\nFinal Score: " + currentScore + "\nLevel: " + currentLevel;
    }

    void UpdateUI()
    {
        if (timerText != null)
        {
            timerText.text = "Time: " + Mathf.Ceil(currentTime).ToString("F0") + "s";
            
            // Color warning
            if (currentTime <= 3)
                timerText.color = Color.red;
            else if (currentTime <= 5)
                timerText.color = Color.yellow;
            else
                timerText.color = Color.white;
        }

        if (scoreText != null)
            scoreText.text = "Score: " + currentScore;

        if (levelText != null)
            levelText.text = "Level: " + currentLevel;
    }

    public static Color GetCharacterColor(CharacterType type)
    {
        switch (type)
        {
            case CharacterType.Mario:
                return new Color(1f, 0f, 0f); // Red
            case CharacterType.Luigi:
                return new Color(0f, 0.8f, 0f); // Green
            case CharacterType.Yoshi:
                return new Color(1f, 1f, 0f); // Yellow
            case CharacterType.Wario:
                return new Color(0.6f, 0f, 0.8f); // Purple
            default:
                return Color.white;
        }
    }

    public static string GetCharacterName(CharacterType type)
    {
        return type.ToString();
    }
}