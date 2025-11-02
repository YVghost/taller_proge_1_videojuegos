using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Asteroid : MonoBehaviour
{
    public float moveSpeed = 2f;     // Velocidad de desplazamiento
    public float rotationSpeed = 50f; // Velocidad de rotaci�n
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.linearDamping = 0;

        // Direcci�n aleatoria
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        rb.linearVelocity = randomDirection * moveSpeed;

        // Rotaci�n aleatoria
        rb.angularVelocity = Random.Range(-rotationSpeed, rotationSpeed);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Projectile"))
        {
            Destroy(other.gameObject); // Destruye el proyectil
            Destroy(gameObject);       // Destruye el asteroide
        }
    }
}
