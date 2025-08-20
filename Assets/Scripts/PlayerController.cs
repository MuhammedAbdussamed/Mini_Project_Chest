using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    public InputActionAsset _inputs;
    private PlayerProperties _playerData;

    [Header("Variables")]
    public Vector2 _playerMoveDirection;

    void Start()
    {
        _inputs.Enable();
        _playerData = PlayerProperties.Instance;
    }

    void Update()
    {
        /*Fonksiyonlar*/
        TransitionRunState();

        /* Inputlar */
        _playerMoveDirection = _inputs.FindActionMap("Movement").FindAction("Move").ReadValue<Vector2>();

        /* Animations */
        _playerData._animator.SetBool("isRunning", _playerData._isRunning);
    }

    void TransitionRunState()
    {
        _playerData._moveDirection = _playerMoveDirection;

        if (_playerMoveDirection.x != 0 || _playerMoveDirection.y != 0)
        {
            _playerData._isRunning = true;
        }
        else
        {
            _playerData._isRunning = false;
        }
    }

    
}
