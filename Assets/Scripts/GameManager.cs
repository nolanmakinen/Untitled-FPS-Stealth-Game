using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject mainMenuUI;
    public GameObject pauseMenuUI;
    public GameObject settingsUI;
    public GameObject introUI;
    public GameObject detectedUI;
    public GameObject player;
    public AudioSource detectedSound;
    public PlayerMovement playerMovement;
    public TMP_InputField fpsInput;

    bool isDetected = false;
    bool isPaused = false;
    bool gameStarted = false;
    public bool canBeDetected = true;
    bool openedFromPause = false;

    void Start()
    {
        mainMenuUI.SetActive(true);
        pauseMenuUI.SetActive(false);
        settingsUI.SetActive(false);
        introUI.SetActive(false);
        detectedUI.SetActive(false);
        player.SetActive(false);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        int defaultFPS = 120;
        Application.targetFrameRate = defaultFPS;
        fpsInput.text = defaultFPS.ToString();
    }

    void Update()
    {
        if (gameStarted && !isDetected && Input.GetKeyDown(KeyCode.Escape))
        {
            if (settingsUI.activeSelf) return;

            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }

        if (isDetected && Input.GetKeyDown(KeyCode.Return))
        {
            ResetAfterDetection();
        }
    }

    public void StartGame()
    {
        mainMenuUI.SetActive(false);
        introUI.SetActive(true);

        StartCoroutine(IntroSequence());
    }

    IEnumerator IntroSequence()
    {
        while (!Input.GetKeyDown(KeyCode.Return))
        {
            yield return null;
        }

        introUI.SetActive(false);
        player.SetActive(true);

        Time.timeScale = 1f;
        gameStarted = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void PauseGame()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
        playerMovement.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        playerMovement.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OpenSettingsFromMain()
    {
        openedFromPause = false;

        settingsUI.SetActive(true);
        mainMenuUI.SetActive(false);
    }

    public void OpenSettingsFromPause()
    {
        openedFromPause = true;

        settingsUI.SetActive(true);
        pauseMenuUI.SetActive(false);
    }

    public void CloseSettings()
    {
        settingsUI.SetActive(false);

        if (openedFromPause)
        {
            pauseMenuUI.SetActive(true);
        }
        else
        {
            mainMenuUI.SetActive(true);
        }
    }

    public void OnPlayerDetected()
    {
        if (isDetected) return;

        isDetected = true;

        detectedUI.SetActive(true);

        if (detectedSound != null)
            detectedSound.Play();

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void ApplyFPS()
    {
        int fps;

        if (int.TryParse(fpsInput.text, out fps))
        {
            if (fps == 0)
            {
                Application.targetFrameRate = -1;
                fpsInput.text = "0";
                return;
            }

            fps = Mathf.Clamp(fps, 1, 9600);

            Application.targetFrameRate = fps;
            fpsInput.text = fps.ToString();
        }
        else
        {
            fpsInput.text = "120";
            Application.targetFrameRate = 120;
        }
    }

    public void ResetAfterDetection()
    {
        StartCoroutine(ResetWithDelay());
    }

    IEnumerator ResetWithDelay()
    {
        canBeDetected = false;
        isDetected = false;
        isPaused = false;
        detectedUI.SetActive(false);
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        playerMovement.enabled = true;
        LightDetector[] detectors = FindObjectsByType<LightDetector>(FindObjectsSortMode.None);
        foreach (LightDetector detector in detectors)
        {
            detector.ResetDetection();
        }
        player.GetComponent<PlayerRespawn>().Respawn();
        yield return new WaitForSeconds(1f);
        canBeDetected = true;
    }
}