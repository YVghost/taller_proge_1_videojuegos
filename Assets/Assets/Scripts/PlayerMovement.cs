using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    public float thrustForce = 5f;       // Fuerza al avanzar
    public float rotationSpeed = 200f;   // Velocidad de rotación
    public float maxSpeed = 6f;          // Velocidad máxima
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;  // No queremos gravedad en el espacio
        rb.linearDamping = 0.2f;       // Un poco de fricción para que no se mueva infinitamente
    }

    void Update()
    {
        Rotate();
        Thrust();
        LimitSpeed();
    }

    void Rotate()
    {
        float rotationInput = Input.GetAxis("Horizontal");
        // Rotamos en el eje Z (2D)
        transform.Rotate(Vector3.forward * -rotationInput * rotationSpeed * Time.deltaTime);
    }

    void Thrust()
    {
        float moveInput = Input.GetAxis("Vertical");
        // Aplicamos fuerza hacia adelante (dirección "up" del sprite)
        if (moveInput > 0)
        {
            rb.AddForce(transform.up * moveInput * thrustForce);
        }
    }

    void LimitSpeed()
    {
        // Limitamos la velocidad para que no se dispare al infinito
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }
}
