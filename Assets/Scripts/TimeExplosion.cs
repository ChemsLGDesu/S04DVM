using UnityEngine;

public class TimeExplosion : MonoBehaviour
{
    public float timeExplosion = 2f;
    public float range = 1f;
    public GameObject circlePrefab;

    private float countDown;

    void Start()
    {
        countDown = timeExplosion;
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        countDown -= Time.deltaTime;
        if (countDown <= 0)
        {
            Explota();
        }
    }

    void Explota()
    {
        GetComponent<SpriteRenderer>().color = Color.green;
        Debug.Log("exploto");

        Collider[] enemigos = Physics(transform.position, range);

        foreach (Collider enemigo in enemigos)
        {
            if (enemigo.CompareTag("Enemy"))
            {
                Destroy(enemigo.gameObject);
                Debug.Log("Enemigo destruido por la explosión");
            }

        }

        if (circlePrefab != null)
        {
            GameObject circulo = Instantiate(circlePrefab, transform.position, Quaternion.identity);
            circulo.transform.localScale = Vector3.one * (range * 2f);
            Debug.Log("Rango de la explosion Detectada");

            Destroy(circulo, 1f);
        }
        else
        {
            print("No se asignó la bomba");
        }
        Destroy(gameObject);
    }
}
