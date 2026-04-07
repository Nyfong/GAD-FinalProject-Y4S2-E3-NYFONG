using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;


    [SerializeField] private TMP_Text coinText;

    [SerializeField] private PlayerController playerController;

    private int coinCount = 0;
    private int gemCount = 0;
    private bool isGameOver = false;
    private Vector3 playerPosition;

    //Level Complete

    [SerializeField] GameObject levelCompletePanel;
    [SerializeField] TMP_Text leveCompletePanelTitle;
    [SerializeField] TMP_Text levelCompleteCoins;





    private int totalCoins = 0;


    // Music
    private AudioSource musicSource;
    private bool isMuted = false;
    private TMP_Text muteButtonText;

    private void Awake()
    {
        instance = this;
        Application.targetFrameRate = 60;
    }

    private void Start()
    {
        UpdateGUI();
        UIManager.instance.fadeFromBlack = true;
        playerPosition = playerController.transform.position;

        FindTotalPickups();
        SetupMusic();
        CreateMuteButton();
    }

    private void SetupMusic()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        AudioClip clip = Resources.Load<AudioClip>("thememusic");
        if (clip != null)
        {
            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.volume = 0.5f;
            musicSource.playOnAwake = false;
            musicSource.Play();
        }
    }

    private void CreateMuteButton()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        // Create button object
        GameObject btnObj = new GameObject("MuteButton");
        btnObj.layer = 5;
        btnObj.transform.SetParent(canvas.transform, false);

        // RectTransform - top right corner
        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(1, 1);
        btnRect.anchorMax = new Vector2(1, 1);
        btnRect.anchoredPosition = new Vector2(-80, -100);
        btnRect.sizeDelta = new Vector2(120, 50);

        // Button background image
        Image btnImage = btnObj.AddComponent<Image>();
        btnImage.color = new Color(0.15f, 0.15f, 0.15f, 0.85f);

        // Button component
        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnImage;
        btn.onClick.AddListener(ToggleMute);

        // Create text child
        GameObject textObj = new GameObject("Text");
        textObj.layer = 5;
        textObj.transform.SetParent(btnObj.transform, false);

        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        muteButtonText = textObj.AddComponent<TextMeshProUGUI>();
        muteButtonText.text = "Music: ON";
        muteButtonText.fontSize = 20;
        muteButtonText.alignment = TextAlignmentOptions.Center;
        muteButtonText.color = Color.white;
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;
        if (musicSource != null)
            musicSource.mute = isMuted;
        if (muteButtonText != null)
            muteButtonText.text = isMuted ? "Music: OFF" : "Music: ON";
    }

    public void IncrementCoinCount()
    {
        coinCount++;
        UpdateGUI();
    }
    public void IncrementGemCount()
    {
        gemCount++;
        UpdateGUI();
    }

    private void UpdateGUI()
    {
        coinText.text = coinCount.ToString();

    }

    public void Death()
    {
        if (!isGameOver)
        {
            // Disable Mobile Controls
            UIManager.instance.DisableMobileControls();
            // Initiate screen fade
            UIManager.instance.fadeToBlack = true;

            // Disable the player object
            playerController.gameObject.SetActive(false);

            // Start death coroutine to wait and then respawn the player
            StartCoroutine(DeathCoroutine());

            // Update game state
            isGameOver = true;

            // Log death message
            Debug.Log("Died");
        }
    }

    public void FindTotalPickups()
    {

        pickup[] pickups = GameObject.FindObjectsByType<pickup>(FindObjectsSortMode.None);

        foreach (pickup pickupObject in pickups)
        {
            if (pickupObject.pt == pickup.pickupType.coin)
            {
                totalCoins += 1;
            }

        }



    }
    public void LevelComplete()
    {


        levelCompletePanel.SetActive(true);
        leveCompletePanelTitle.text = "LEVEL COMPLETE";



        levelCompleteCoins.text = "COINS COLLECTED: "+ coinCount.ToString() +" / " + totalCoins.ToString();

    }

    public IEnumerator DeathCoroutine()
    {
        yield return new WaitForSeconds(1f);
        playerController.transform.position = playerPosition;

        // Wait for 2 seconds
        yield return new WaitForSeconds(1f);

        // Check if the game is still over (in case player respawns earlier)
        if (isGameOver)
        {
            SceneManager.LoadScene(1);


        }
    }

}
