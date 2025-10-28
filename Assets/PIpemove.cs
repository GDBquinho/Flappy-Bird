using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    public float velocidade = 3f;

    void Update()
    {
        transform.position += Vector3.left * velocidade * Time.deltaTime;

        if (transform.position.x < -17f)
        {
            Destroy(gameObject);
        }
    }
}