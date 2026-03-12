using UnityEngine;
using UnityEngine.InputSystem;

public class Movimiento : MonoBehaviour
{
    Rigidbody2D rb; // referencia al Rigidbody2D del personaje (para moverlo con físicas)
    Vector2 move; // guarda el movimiento que viene del input (x = izquierda/derecha)
    PlayerInput input; // sistema de input nuevo de Unity
    private Animator animator; // referencia al Animator para cambiar animaciones
    public float speed; // velocidad de movimiento horizontal
    public float Jumpforce; // fuerza del salto
    public bool isgrounded; // indica si el personaje está tocando el suelo

    void Start()
    {
        // aquí obtenemos los componentes del mismo objeto
        rb = GetComponent<Rigidbody2D>(); // cogemos el rigidbody del personaje
        animator = GetComponent<Animator>(); // cogemos el animator
        input = GetComponent<PlayerInput>(); // cogemos el sistema de input
    }

    // Update se ejecuta cada frame
    void Update()
    {
        // leemos el input del jugador de la acción llamada "moverse"
        move = input.actions["moverse"].ReadValue<Vector2>();

        // cambiamos el parámetro Horizontal del animator
        // usamos valor absoluto para que la animación funcione igual izquierda o derecha
        animator.SetFloat("Horizontal", Mathf.Abs(rb.linearVelocityX));

        // enviamos al animator si estamos en el suelo o no
        animator.SetBool("IsGround", isgrounded);
    }

    private void FixedUpdate()
    {
        // FixedUpdate se usa para físicas
        // movemos el personaje en X según el input y la velocidad
        rb.linearVelocityX = move.x * speed;
    }

    // función que se llama cuando se pulsa el botón de salto
    public void OnJump(InputAction.CallbackContext context)
    {
        // comprobamos que el botón se ha pulsado y que estamos en el suelo
        if (context.performed && isgrounded)
        {
            // aplicamos la velocidad de salto en Y
            // mantenemos la velocidad en X
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Jumpforce);

            // ponemos grounded en false porque estamos en el aire
            isgrounded = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // cuando colisionamos con algo
        // comprobamos si ese objeto tiene el tag "suelo"
        if (collision.gameObject.CompareTag("suelo"))
        {
            // si es suelo, entonces estamos tocando el suelo
            isgrounded = true;
        }
    }
}
