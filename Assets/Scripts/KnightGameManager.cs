using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class KnightGameManager : MonoBehaviour
{
    public static KnightGameManager Instance { get; private set; }

    private const float RespawnDelay = 1.25f;

    private PlayerController playerController;
    private Health playerHealth;
    private Health bossHealth;
    private Vector3 respawnPoint;
    private int totalCoins;
    private int collectedCoins;
    private int enemiesDefeated;
    private bool introActive = true;
    private bool pauseActive;
    private bool gameWon;
    private bool gameLost;
    private bool isRespawning;
    private string bossName = "Boss";
    private string statusMessage = "Di qua tung khu, ha quai va nhat du coin de mo cong dich.";

    public int PlayerCurrentHealth => playerHealth != null ? playerHealth.CurrentHealth : 0;
    public int PlayerMaxHealth => playerHealth != null ? playerHealth.MaxHealth : 0;
    public float PlayerHealthRatio => playerHealth != null && playerHealth.MaxHealth > 0 ? (float)playerHealth.CurrentHealth / playerHealth.MaxHealth : 0f;
    public int TotalCoins => totalCoins;
    public int CollectedCoins => collectedCoins;
    public int EnemiesDefeated => enemiesDefeated;
    public string ComboState => playerController != null && playerController.ComboStep > 0 ? $"Combo {playerController.ComboStep}" : "Combo 0";
    public string SkillState => playerController == null
        ? "Khong co"
        : playerController.IsDashing
            ? "Dang luot chem"
            : playerController.CanUseSkill
                ? "San sang"
                : $"Hoi chieu {Mathf.Max(0f, playerController.SkillCooldownRemaining):0.0}s";
    public string StatusMessage => statusMessage;
    public bool HasActiveBoss => bossHealth != null && !bossHealth.IsDead && bossHealth.gameObject.activeInHierarchy;
    public float BossHealthRatio => bossHealth != null && bossHealth.MaxHealth > 0 ? (float)bossHealth.CurrentHealth / bossHealth.MaxHealth : 0f;
    public int BossCurrentHealth => bossHealth != null ? bossHealth.CurrentHealth : 0;
    public int BossMaxHealth => bossHealth != null ? bossHealth.MaxHealth : 0;
    public string BossName => bossName;
    public bool IntroActive => introActive;
    public bool PauseActive => pauseActive;
    public bool GameWon => gameWon;
    public bool GameLost => gameLost;
    public float SkillCooldownRatio => playerController != null ? playerController.SkillCooldownRatio : 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 0f;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (introActive)
        {
            if (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame)
            {
                StartRun();
            }

            return;
        }

        if (!gameWon && !gameLost && keyboard.escapeKey.wasPressedThisFrame)
        {
            SetPauseState(!pauseActive);
        }

        if ((gameWon || gameLost) && keyboard.rKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void RegisterPlayer(PlayerController controller, Health health)
    {
        playerController = controller;
        RegisterPlayer(health);

        if (controller != null)
        {
            respawnPoint = controller.transform.position;
        }
    }

    public void RegisterPlayer(Health health)
    {
        if (playerHealth == health || health == null)
        {
            return;
        }

        if (playerHealth != null)
        {
            playerHealth.Died -= OnPlayerDied;
        }

        playerHealth = health;
        playerHealth.Died += OnPlayerDied;
    }

    public void RegisterBoss(Health health, string displayName)
    {
        bossHealth = health;
        if (!string.IsNullOrWhiteSpace(displayName))
        {
            bossName = displayName;
        }
    }

    public bool AreGameplayInputsLocked()
    {
        return introActive || pauseActive;
    }

    public void RegisterCoin()
    {
        totalCoins++;
    }

    public void CollectCoin()
    {
        collectedCoins++;
        statusMessage = collectedCoins >= totalCoins
            ? "Du coin roi. Di toi cong dich."
            : "Tiep tuc qua map va nhat du coin.";

        if (totalCoins > 0 && collectedCoins >= totalCoins)
        {
            statusMessage = "Du coin roi. Di toi cong dich.";
        }
    }

    public void NotifyEnemyDefeated()
    {
        enemiesDefeated++;
    }

    public void SetStatus(string message)
    {
        if (!string.IsNullOrWhiteSpace(message))
        {
            statusMessage = message;
        }
    }

    public void SetCheckpoint(Vector3 checkpointPosition)
    {
        respawnPoint = checkpointPosition;
        statusMessage = "Da luu checkpoint.";
    }

    public bool CanFinishLevel()
    {
        return totalCoins > 0 && collectedCoins >= totalCoins && !gameLost;
    }

    public void CompleteLevel()
    {
        if (gameLost)
        {
            return;
        }

        gameWon = true;
        statusMessage = "Qua man thanh cong. Bam R de choi lai.";
    }

    private void OnPlayerDied(Health deadHealth)
    {
        if (isRespawning || gameWon)
        {
            return;
        }

        StartCoroutine(RespawnPlayerRoutine());
    }

    private System.Collections.IEnumerator RespawnPlayerRoutine()
    {
        isRespawning = true;
        statusMessage = "Bi ha roi. Dang hoi sinh tai checkpoint...";
        yield return new WaitForSeconds(RespawnDelay);

        if (playerController == null || playerHealth == null)
        {
            gameLost = true;
            isRespawning = false;
            yield break;
        }

        playerHealth.ResetHealthToMax();
        playerController.RespawnAt(respawnPoint);
        statusMessage = "Quay lai chien tiep.";
        isRespawning = false;
    }

    private void StartRun()
    {
        introActive = false;
        pauseActive = false;
        Time.timeScale = 1f;
        statusMessage = "Bat dau hanh trinh. Ha quai va mo cong dich.";
    }

    private void SetPauseState(bool paused)
    {
        if (introActive || gameWon || gameLost)
        {
            return;
        }

        pauseActive = paused;
        Time.timeScale = pauseActive ? 0f : 1f;
        if (!pauseActive)
        {
            statusMessage = "Quay lai chien tiep.";
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Time.timeScale = 1f;
        }
    }

    private void OnGUI()
    {
        KnightHudCanvas hudCanvas = FindAnyObjectByType<KnightHudCanvas>();
        if (hudCanvas != null && hudCanvas.IsReady)
        {
            return;
        }

        GUIStyle titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 24,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft,
            normal = { textColor = Color.white }
        };

        GUIStyle bodyStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 16,
            normal = { textColor = new Color(0.93f, 0.97f, 1f, 1f) }
        };

        GUIStyle centeredTitleStyle = new GUIStyle(titleStyle)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 32
        };

        GUIStyle centeredBodyStyle = new GUIStyle(bodyStyle)
        {
            alignment = TextAnchor.MiddleCenter
        };

        int healthValue = playerHealth != null ? playerHealth.CurrentHealth : 0;
        int maxHealth = playerHealth != null ? playerHealth.MaxHealth : 0;
        string skillState = "Khong co";
        string comboState = playerController != null && playerController.ComboStep > 0
            ? $"Combo {playerController.ComboStep}"
            : "Combo 0";
        if (playerController != null)
        {
            skillState = playerController.IsDashing
                ? "Dang luot chem"
                : playerController.CanUseSkill
                    ? "San sang"
                    : $"Hoi chieu {Mathf.Max(0f, playerController.SkillCooldownRemaining):0.0}s";
        }

        GUI.Label(new Rect(16, 12, 500, 30), "Knight Adventure 2D", titleStyle);
        GUI.Label(new Rect(16, 48, 400, 24), $"HP: {healthValue}/{maxHealth}", bodyStyle);
        GUI.Label(new Rect(16, 72, 400, 24), $"Coin: {collectedCoins}/{totalCoins}", bodyStyle);
        GUI.Label(new Rect(16, 96, 400, 24), $"Quai da ha: {enemiesDefeated}", bodyStyle);
        GUI.Label(new Rect(16, 120, 420, 24), $"{comboState} | Ky nang: {skillState}", bodyStyle);
        GUI.Label(new Rect(16, 148, 900, 24), "Di chuyen: A/D hoac <- -> | Nhay: Space/W/Up | Ngoi: S/Down | Chay: Left Shift | Danh: J/chuot trai | Luot chem: K/chuot phai", bodyStyle);
        GUI.Label(new Rect(16, 172, 760, 24), statusMessage, bodyStyle);

        if (bossHealth != null && !bossHealth.IsDead && bossHealth.gameObject.activeInHierarchy)
        {
            float ratio = bossHealth.MaxHealth > 0 ? (float)bossHealth.CurrentHealth / bossHealth.MaxHealth : 0f;
            float barWidth = 420f;
            float barHeight = 20f;
            float x = (Screen.width - barWidth) * 0.5f;
            float y = 18f;

            GUI.Box(new Rect(x - 4f, y - 24f, barWidth + 8f, barHeight + 32f), bossName);
            GUI.Box(new Rect(x, y, barWidth, barHeight), string.Empty);

            Color previousColor = GUI.color;
            GUI.color = new Color(0.82f, 0.14f, 0.14f, 1f);
            GUI.DrawTexture(new Rect(x + 2f, y + 2f, Mathf.Max(0f, (barWidth - 4f) * ratio), barHeight - 4f), Texture2D.whiteTexture);
            GUI.color = previousColor;

            GUI.Label(new Rect(x + 150f, y - 2f, 160f, 24f), $"{bossHealth.CurrentHealth}/{bossHealth.MaxHealth}", bodyStyle);
        }

        if (gameWon)
        {
            GUI.Label(new Rect(16, 210, 560, 30), "Thang roi. Bam R de choi lai.", titleStyle);
        }
        else if (gameLost)
        {
            GUI.Label(new Rect(16, 210, 560, 30), "Nhan vat da guc. Bam R de choi lai.", titleStyle);
        }

        if (introActive)
        {
            DrawOverlay(new Rect(Screen.width * 0.5f - 300f, Screen.height * 0.5f - 150f, 600f, 300f), new Color(0.05f, 0.08f, 0.14f, 0.92f));
            GUI.Label(new Rect(Screen.width * 0.5f - 250f, Screen.height * 0.5f - 110f, 500f, 46f), "Knight Adventure 2D", centeredTitleStyle);
            GUI.Label(new Rect(Screen.width * 0.5f - 250f, Screen.height * 0.5f - 44f, 500f, 28f), "Qua tung khu, ha quai, nhat coin va danh bai Kuro Boss.", centeredBodyStyle);
            GUI.Label(new Rect(Screen.width * 0.5f - 260f, Screen.height * 0.5f + 4f, 520f, 28f), "Dieu khien: A/D di chuyen | Space nhay | J danh | K luot chem | Esc pause", centeredBodyStyle);
            GUI.Label(new Rect(Screen.width * 0.5f - 180f, Screen.height * 0.5f + 78f, 360f, 32f), "Bam Enter hoac Space de bat dau", centeredTitleStyle);
        }
        else if (pauseActive)
        {
            DrawOverlay(new Rect(Screen.width * 0.5f - 240f, Screen.height * 0.5f - 120f, 480f, 240f), new Color(0.04f, 0.06f, 0.1f, 0.88f));
            GUI.Label(new Rect(Screen.width * 0.5f - 160f, Screen.height * 0.5f - 72f, 320f, 40f), "Tam Dung", centeredTitleStyle);
            GUI.Label(new Rect(Screen.width * 0.5f - 200f, Screen.height * 0.5f - 8f, 400f, 28f), "Bam Esc de tiep tuc", centeredBodyStyle);
            GUI.Label(new Rect(Screen.width * 0.5f - 210f, Screen.height * 0.5f + 28f, 420f, 28f), "J de combo, K de luot chem, tim hoi mau roi di tiep.", centeredBodyStyle);
        }
    }

    private void DrawOverlay(Rect rect, Color color)
    {
        Color previousColor = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = previousColor;
    }
}
