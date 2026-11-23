using UnityEngine;
using UnityEngine.InputSystem;

public class TopDownController : MonoBehaviour
{
    [SerializeField] private float _speed = 6f;
    [SerializeField] private float _turnSpeed = 720f;  // градусов в секунду

    private CharacterController _controller;
    private InputAction _moveAction;

    void Start()
    {
        _controller = GetComponent<CharacterController>();
        _moveAction = InputSystem.actions.FindAction("Move");
    }

    void Update()
    {
        // Камера сверху не поворачивается, поэтому двигаемся прямо по осям мира:
        // W - вперед по Z, D - вправо по X
        Vector2 input = _moveAction.ReadValue<Vector2>();
        Vector3 direction = new Vector3(input.x, 0, input.y);

        // Плавно разворачиваем персонажа в сторону движения
        if (direction != Vector3.zero)
        {
            Quaternion target = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, _turnSpeed * Time.deltaTime);
        }

        // SimpleMove сам добавляет гравитацию и сам учитывает время кадра
        _controller.SimpleMove(direction * _speed);
    }
}