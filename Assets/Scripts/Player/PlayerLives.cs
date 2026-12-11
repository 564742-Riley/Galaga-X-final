using UnityEngine;
using UnityEngine.UI;

public class PlayerLives : MonoBehaviour
{

    public int Lives = 3;
    public Image[]livesUI;
    public GameObject explosionPrefab;
    public GameObject PlayerExplosionPrefab;
    [SerializeField] public GameOverScreen _gameOverScreen;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.gameObject.tag == "Enemy")
        {
            Destroy(collision.collider.gameObject);
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Lives -= 1;  
            for(int i = 0; i < livesUI.Length; i++)
            {
                if( i < Lives)
                {
                    livesUI[i].enabled = true;
                }
                else
                {
                    livesUI[i].enabled = false;
                }
            }
            if(Lives <= 0)
            {
                Destroy(gameObject);
                Instantiate(PlayerExplosionPrefab, transform.position, Quaternion.identity);
                _gameOverScreen.Show();
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy Projectile")
        {
            Destroy(collision.gameObject);
            Lives -= 1;
            for (int i = 0; i < livesUI.Length; i++)
            {
                if (i < Lives)
                {
                    livesUI[i].enabled = true;
                }
                else
                {
                    livesUI[i].enabled = false;
                }
            }
            if (Lives <= 0)
            {
                Destroy(gameObject);
                Instantiate(PlayerExplosionPrefab, transform.position, Quaternion.identity);
                _gameOverScreen.Show();
                AudioManager.instance.PlaySFX("Explosion");
            }
        }
    }

}
