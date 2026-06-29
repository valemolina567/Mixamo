using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float gravity = -9.81f;

    private CharacterController controller;
    private Animator animator;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        Vector3 move = Vector3.zero;
        // Flecha derecha: avanzar
        if (Input.GetKey(KeyCode.RightArrow))
        {
            move = transform.forward;
        }
        // Flecha izquierda: retroceder
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            move = -transform.forward;
        }
        // Mover
        controller.Move(move * moveSpeed * Time.deltaTime);
        // Animación
        animator.SetBool("estaCaminando", move != Vector3.zero);
        // Gravedad
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}