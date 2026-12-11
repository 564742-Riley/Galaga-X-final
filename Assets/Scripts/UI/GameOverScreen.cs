using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{

    [SerializeField] public CanvasGroup canvesGroup;

    public void Awake()
    {
        Hide();
    }

    public void Show()
    {
        canvesGroup.alpha = 1f;
        canvesGroup.interactable = true;
        canvesGroup.blocksRaycasts = true;
        AudioManager.instance.PlaySFX("Game Over");

        Time.timeScale = 0f;
    }

    public void Hide()
    {
        canvesGroup.alpha = 0f;
        canvesGroup.interactable = false;
        canvesGroup.blocksRaycasts = false;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameScene");
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void PlaySFX()
    {
        AudioManager.instance.PlaySFX("Button Click");
    }
}
