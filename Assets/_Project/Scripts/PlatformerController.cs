using UnityEngine;
using UnityEngine.InputSystem;

public class PlatformerController : MonoBehaviour
{
    [SerializeField] private float _speed = 6f;
    [SerializeField] private float _jumpSpeed = 10f;
    [SerializeField] private float _gravity = -25f;

    private const float GroundedVelocity = -2f;  // небольшая скорость вниз, чтобы персонаж плотно стоял на полу

    private CharacterController _controller;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private float _verticalVelocity;

    void Start()
    {
        _controller = GetComponent<CharacterController>();
        _moveAction = InputSystem.actions.FindAction("Move");
        _jumpAction = InputSystem.actions.FindAction("Jump");
    }

    void Update()
    {
        // В платформере с видом сбоку двигаемся только по оси X
        float input = _moveAction.ReadValue<Vector2>().x;

        // Разворачиваем персонажа лицом туда, куда он идет
        if (input != 0)
        {
            transform.forward = new Vector3(input, 0, 0);
        }

        // Прыжок и гравитация
        if (_controller.isGrounded)
        {
            _verticalVelocity = GroundedVelocity;
            if (_jumpAction.WasPressedThisFrame())
            {
                _verticalVelocity = _jumpSpeed;
            }
        }
        _verticalVelocity += _gravity * Time.deltaTime;

        Vector3 velocity = new Vector3(input * _speed, _verticalVelocity, 0);
        _controller.Move(velocity * Time.deltaTime);
    }
}
