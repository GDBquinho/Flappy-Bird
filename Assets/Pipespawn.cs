using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject prefabCano;
    public float intervaloSpawn = 2f;
    public float alturaMinima = -2f;
    public float alturaMaxima = 2f;

    private float timer = 0f;
    private bool estaSpawnando = true;

    void Start()
    {
        SpawnarCano();
    }

    void Update()
    {
        if (!estaSpawnando)
            return;

        timer += Time.deltaTime;

        if (timer >= intervaloSpawn)
        {
            SpawnarCano();
            timer = 0f;
        }
    }

    void SpawnarCano()
    {
        float alturaAleatoria = Random.Range(alturaMinima, alturaMaxima);
        Vector3 posicao = new Vector3(transform.position.x, alturaAleatoria, 0);

        Instantiate(prefabCano, posicao, Quaternion.identity);
    }

    public void PararSpawn()
    {
        estaSpawnando = false;
    }
}