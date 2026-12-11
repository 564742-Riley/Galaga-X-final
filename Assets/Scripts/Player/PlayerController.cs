using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;

    private float hInput = 0f;

    void Start()
    {
        Time.timeScale = 1f;
      
    }

    void Update()
    {
        transform.Translate(Vector2.right * hInput * moveSpeed * Time.deltaTime);
    }

    public void MoveLeft()
    {
        hInput = -1f;
    }

    public void MoveRight()
    {
        hInput = 1f;
    }

    public void StopMoving()
    {
        hInput = 0f;
    }
}