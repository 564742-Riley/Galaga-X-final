using UnityEngine;
using TMPro;

public class EnemyCounter : MonoBehaviour
{
    GameObject[] enemies;

    public TMP_Text enemyCountText;
    public GameObject VictoryPanel;

    void Start()
    {
        VictoryPanel.SetActive(false);
    }

    void Update()
    {
        enemies = GameObject.FindGameObjectsWithTag("Enemy");

        enemyCountText.text = "Enemies: " + enemies.Length.ToString();

        if (enemies.Length == 0)
        {
            VictoryPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}