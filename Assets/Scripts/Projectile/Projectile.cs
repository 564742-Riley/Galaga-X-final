using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float moveSpeed;
    public GameObject ExplosionPrefab;
    private PointManager pointManager;
    public GameObject PointPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pointManager = GameObject.Find("PointManager").GetComponent<PointManager>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.up * moveSpeed * Time.deltaTime);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Enemy")
        {
            Instantiate(ExplosionPrefab, transform.position, Quaternion.identity);
            GameObject points = Instantiate(PointPrefab, transform.position, Quaternion.identity);
            Destroy(points, 0.5f);
            Destroy(collision.gameObject);
            pointManager.Updatescore(100);
            Destroy(gameObject);
            AudioManager.instance.PlaySFX("Explosion");
        }

        if(collision.gameObject.tag == "Boundary")
        {
            Destroy(gameObject);
        }

    }
}
