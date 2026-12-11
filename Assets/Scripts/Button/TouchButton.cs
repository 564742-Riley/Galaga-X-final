using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class TouchButton : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerExitHandler
{
    public PlayerController player;
    public bool isLeft;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player == null)
        {
           
            return;
        }

        if (isLeft)
        {
            player.MoveLeft();
        }
        else
        {
            player.MoveRight();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (player != null)
            player.StopMoving();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (player != null)
            player.StopMoving();
    }


    public void LoadGameScene(PointerEventData eventData)
    {
        SceneManager.LoadScene("GameScene");
    }

    public void QuitGame(PointerEventData eventData)
    {
        Application.Quit();
    }

}
