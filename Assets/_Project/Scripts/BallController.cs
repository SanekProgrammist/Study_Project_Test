using UnityEngine;
using UnityEngine.InputSystem;

public class BallController : MonoBehaviour
{
    [SerializeField] private float _force = 10f;
    [SerializeField] private float _jumpForce = 5f;
    [SerializeField] private float _groundCheckDistance = 0.6f;  // чуть больше радиуса шара
    [SerializeField] private Transform _cameraTransform;

    private Rigidbody _rb;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private Vector3 _direction;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _moveAction = InputSystem.actions.FindAction("Move");
        _jumpAction = InputSystem.actions.FindAction("Jump");
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Направление относительно камеры - как в контроллере от третьего лица
        Vector2 input = _moveAction.ReadValue<Vector2>();
        Quaternion cameraYaw = Quaternion.Euler(0, _cameraTransform.eulerAngles.y, 0);
        _direction = cameraYaw * new Vector3(input.x, 0, input.y);

        // Прыжок - одиночный импульс, и только если шар касается земли
        if (_jumpAction.WasPressedThisFrame() && IsGrounded())
        {
            _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        // Постоянную силу прикладываем там, где работает физика
        _rb.AddForce(_direction * _force);
    }

    private bool IsGrounded()
    {
        // Луч из центра шара вниз: если он во что-то упирается, шар стоит на земле
        return Physics.Raycast(transform.position, Vector3.down, _groundCheckDistance);
    }
}
