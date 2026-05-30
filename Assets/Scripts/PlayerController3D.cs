using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController3D : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    [SerializeField] private float moveSpeed = 15f;

    private Rigidbody rb;
    private Vector2 inputVector = Vector2.zero;
    private Vector3 moveDirection = Vector3.zero;

    public InputSystem_Actions inputs;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        inputs = new();
    }

    private void OnEnable()
    {
        inputs.Enable();
        inputs.Player.Move.performed += ctx => inputVector = ctx.ReadValue<Vector2>();
        inputs.Player.Move.canceled += ctx => inputVector = Vector2.zero;
    }

    private void OnDisable()
    {
        inputs.Disable();
    }

    public void InputVectorMagnitude()
    {
        print(inputVector.magnitude);
    }

    private void Update()
    {
        moveDirection = new Vector3(inputVector.x, 0f, inputVector.y);
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MovePlayer()
    {
        rb.AddForce(moveDirection * moveSpeed, ForceMode.Force);

        if (moveDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * 10f);
        }
    }
}